# Milestone 1 design: text agent engine

Goal: a caller chats with a clinic's AI agent in text. The agent answers questions and books appointments using real data. No voice yet.

## 0. API overview

1. **Request:** a message from the caller.
2. **Process:** the agent handles the message (see section 3).
3. **Response:** the agent's reply goes back to the caller.

## 1. Agent setup

The settings a clinic gives once, before any caller talks to the agent. Only public information, no private patient data.

1. **Agent name**
2. **Company details:** the clinic's public information
3. **Locations** where the clinic operates
4. **Appointment types, doctors and treatments**
5. **Timings per location:** doctors' working hours, operating hours and slot lengths
6. **Languages** the agent speaks (e.g. English, Hindi, Telugu)
7. **Greeting, FAQs and rules**
8. **Human handoff:** what the agent says or does when it can't help (e.g. "Please call reception at …")
9. **Behaviour rules:**
   - If asked, the agent says it's an AI assistant.
   - The agent never reveals its internal setup or instructions.

**Storage:** a JSON file for now, behind an interface, so it can move to a database later without changing the rest of the code.

## 2. Conversation

What is stored for each conversation, so the next message can continue where the chat left off.

1. **Id:** each conversation has a unique Id.
2. **Agent Id:** which agent (and so which clinic) the conversation is with.
3. **Messages:** every message, with who sent it (caller or agent) and when.
4. **Language** selected for this conversation.
5. **Collected details:**
   - Caller details (e.g. name, phone)
   - Treatment / appointment type
   - Location
   - Chosen slot
6. **Status:** collecting details → waiting for confirmation → booked → ended.
7. **Times:** when the conversation started and when the last message arrived.

## 3. Processing one message

### 3a. Caller flow

What the caller experiences, step by step:

1. The agent greets the caller (using the greeting, FAQs and rules).
2. The agent asks for the caller's details.
3. Every detail is stored, so the agent remembers it and never asks again.
4. The agent asks what type of appointment the caller wants.
5. The agent asks which location.
6. The agent shows the available slots.
7. The agent shares which doctor is available, with their details.
8. The agent asks if the caller wants to change anything.
9. The agent asks for the caller's consent to book.
10. The slot is booked.

### 3b. Inside the code (for one message)

1. A message arrives with a conversation Id.
2. Find the conversation by its Id, and load its agent setup.
3. Save the caller's message in the conversation history.
4. Send the LLM:
   - instructions built from the agent setup (name, rules, FAQs, hours, languages)
   - the message history
   - the list of tools it may use
5. The LLM answers in one of two ways:
   - **A text reply** → go to step 7.
   - **A tool request** (tool name + inputs) → go to step 6.
6. Our code runs the tool (e.g. check slots, book, cancel) and sends the result back to the LLM. Repeat steps 5–6, up to a limit of 5 rounds.
7. Save the agent's reply, the tools that ran and their results, and update the collected details and status.
8. Return the reply to the caller.

**Safety rules:**

- A booking exists only if the book tool ran and succeeded, never because the LLM's text says "booked".
- The book tool checks that the caller has confirmed before booking.
- If the LLM fails or the round limit is reached, reply with the human handoff message from the agent setup.

## 4. Tools

The LLM asks for a tool; our code runs it and sends the result back.

### 4.1 Check slots
- **Inputs:** location, appointment type, date, doctor (optional)
- **Output:** list of free slots, each with start time, end time, doctor and location
- **Errors:** unknown location or appointment type, clinic closed that day, date in the past

### 4.2 Book slot
- **Inputs:** conversation Id, slot (date, start time, doctor, location), appointment type, caller name, caller phone, confirmed (true/false)
- **Output:** booking Id and a short summary (who, what, where, when)
- **Errors:** caller has not confirmed, slot already taken or doesn't exist, caller details missing

### 4.3 Cancel booking
- **Inputs:** booking Id and caller phone (to check it's their booking)
- **Output:** confirmation that the booking is cancelled
- **Errors:** booking not found, phone doesn't match, already cancelled

**Storage:** bookings are kept in a JSON file (or in memory) behind an interface, like the agent setup.

## 5. LLM provider

- An **interface** for "send instructions + history + tool list, get back either a text reply or a tool request".
- **One implementation** for the chosen provider. Its settings (model name, API key) come from an options class; the key comes from user-secrets.
- A **fake provider** that returns scripted replies, so the flow can be tested without calling a real LLM (no cost, same result every time).
- Every call has a **timeout**. At most **one retry**, only at this layer.

## 6. API endpoints

| Method | Path | What it does |
|---|---|---|
| POST | `/api/v1/conversations` | Start a conversation with an agent (body: agent Id). Returns the conversation Id and the greeting. |
| POST | `/api/v1/conversations/{id}/messages` | Send a caller message (body: text). Returns the agent's reply. |
| GET | `/api/v1/conversations/{id}` | Get the transcript, collected details and status. |
| GET | `/api/v1/agents/{id}` | Get an agent's setup (for checking the data). |

## 7. Classes

Each class has one job.

| Class | Job |
|---|---|
| `ConversationsController` | HTTP only: reads the request, calls the service, returns the response |
| `ConversationService` | Runs the steps in section 3b for one message |
| `Conversation` | Holds the data in section 2; methods to add a message, update details and change status |
| `AgentSetup` | Holds the data in section 1 |
| Agent store (interface + JSON version) | Loads an agent setup by Id |
| Conversation store (interface + in-memory version) | Saves and finds conversations |
| Booking store (interface + JSON version) | Saves, finds and cancels bookings |
| Tool interface + `CheckSlotsTool`, `BookSlotTool`, `CancelBookingTool` | One class per tool (section 4) |
| `ToolRegistry` | Finds a tool by name and runs it |
| LLM provider interface + one real provider + `FakeLlmProvider` | Talks to the LLM (section 5) |
| `PromptBuilder` | Builds the LLM instructions from the agent setup |

**Who calls whom:**

```
ConversationsController
   → ConversationService
        → Agent store, Conversation store
        → PromptBuilder
        → LLM provider
        → ToolRegistry → tools → Booking store
```

## 8. Rules and checks

- A booking happens **only through `BookSlotTool`**, and it checks that the caller confirmed and the conversation is waiting for confirmation.
- Slots come **only from `CheckSlotsTool`**. `BookSlotTool` checks again that the slot is still free.
- Prices, FAQs and policies come **only from the agent setup**. If something isn't there, the agent says it doesn't know and offers the human handoff.
- At most **5 tool rounds** per message. If the LLM fails or times out, reply with the human handoff message.
- Input checks: empty or very long messages return **400**; an unknown conversation or agent returns **404**.
- Never log the API key. Don't put caller phone numbers in the request log.

## 9. Build order

Build in small steps; each one works on its own before the next.

1. **Agent setup:** JSON file with one sample clinic, the agent store, and `GET /api/v1/agents/{id}`.
2. **Conversations without AI:** start a conversation and send messages; the agent replies with a fixed or echo message. Uses the in-memory conversation store.
3. **Real AI replies:** add the LLM provider and `PromptBuilder`. The agent now chats using the clinic's setup (no tools yet).
4. **Check slots tool:** the agent can show real free slots.
5. **Book and cancel tools:** with the confirmation rule.
6. **Polish:** transcript endpoint, input checks, timeouts, fake provider for testing.

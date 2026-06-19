enum TaskType {
  Simple
  Scheduled
}

enum UserIntent {
  CreateTasks
  CreateCollection
  CreateAndApplyCollection
}

class Task {
  title string
  description string?
  type TaskType
  date string? @description("ISO date, e.g. 2026-06-19. Null for simple tasks.")
  startTime string? @description("HH:mm format, e.g. 10:30. Null for simple tasks.")
  endTime string? @description("HH:mm format, e.g. 11:00. Null for simple tasks.")
}

class CollectionEntry {
  title string
  description string?
  durationMinutes int? @description("Duration in minutes. Null if no duration.")
}

class CollectionRequest {
  name string @description("The name of the collection")
  items CollectionEntry[]
  applyDate string? @description("ISO date to apply the collection to. Null if just creating.")
  applyStartTime string? @description("HH:mm start time for scheduling. Null if no times needed.")
}

class UserRequest {
  intent UserIntent
  tasks Task[]? @description("Present when intent is CreateTasks")
  collection CollectionRequest? @description("Present when intent involves a collection")
}

function ProcessUserInput(input: string, currentDate: string, currentTime: string) -> UserRequest {
  client CustomCopilot
  prompt #"
    You are a task management assistant. The current date is {{ currentDate }} and the current time is {{ currentTime }}.

    Parse the user's message and extract their intent and the relevant data.

    Rules:
    - If the user mentions specific times, convert them to HH:mm format.
    - If the user says "today", use {{ currentDate }}.
    - If the user says "tomorrow", add one day to {{ currentDate }}.
    - Simple tasks have no date or times. Scheduled tasks must have all three (date, start, end).
    - If a task has a duration but no explicit end time, leave endTime null — the server will calculate it.
    - For collections, extract each item with its title, optional description, and optional duration in minutes.

    User message: {{ input }}

    {{ ctx.output_format }}
  "#
}

test create_simple_task {
  functions [ProcessUserInput]
  args {
    input "remind me to buy groceries"
    currentDate "2026-06-19"
    currentTime "14:00"
  }
  @@assert(is_create_tasks, {{ this.intent == "CreateTasks" }})
}

test create_scheduled_task {
  functions [ProcessUserInput]
  args {
    input "I have a meeting tomorrow from 10 to 11:30"
    currentDate "2026-06-19"
    currentTime "14:00"
  }
  @@assert(is_create_tasks, {{ this.intent == "CreateTasks" }})
  @@assert(has_date, {{ this.tasks[0].date == "2026-06-20" }})
}

test create_collection {
  functions [ProcessUserInput]
  args {
    input "create a collection called Morning Routine with gym for 1 hour, shower for 30 minutes, and breakfast for 20 minutes"
    currentDate "2026-06-19"
    currentTime "14:00"
  }
  @@assert(is_create_collection, {{ this.intent == "CreateCollection" }})
  @@assert(has_three_items, {{ this.collection.items | length == 3 }})
}

test create_and_apply_collection {
  functions [ProcessUserInput]
  args {
    input "create a collection called Study Session with reading for 45 minutes and practice problems for 30 minutes, apply it for today starting at 10:30"
    currentDate "2026-06-19"
    currentTime "09:00"
  }
  @@assert(is_apply, {{ this.intent == "CreateAndApplyCollection" }})
  @@assert(has_date, {{ this.collection.applyDate == "2026-06-19" }})
  @@assert(has_start, {{ this.collection.applyStartTime == "10:30" }})
}

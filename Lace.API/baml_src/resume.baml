enum Status {
  Pending
  InProgress
  Complete
}

class TodoItem {
  Title string
  Description string
  DueDate string @description("The due date formatted as a date or datetime string")
  Status Status
}

function CreateTodoItems(input: string) -> TodoItem[] {
  client CustomCopilot 
  prompt #"
    Extract all todo items from the following text:
    {{ input }}

    {{ ctx.output_format }}
  "#
}

test multiple_todo_creation {
  functions [CreateTodoItems]
  args {
    input #"
      Hey, I need to buy groceries for the week by this Wednesday, and also please remind me to finish the quarterly report by Friday afternoon. Both are pending right now.
    "#
  }
  @@assert(correct_length, {{ this | length == 2 }})
}

test one_todo_creation {
  functions [CreateTodoItems]
  args {
    input #"
      I really have to pick up my kid from school this afternoon. It's currently my lunch break.
    "#
  }
  @@assert(correct_length, {{ this | length == 1 }})
}

const inputs = document.querySelectorAll(".editableUponDoubleClickInput");
inputs.forEach((input) => {
  input.addEventListener("dblclick", () => {
    console.log("double clicked!!!");

    input.removeAttribute("readonly");
  });
  input.addEventListener("blur", () => {
    if (!input.hasAttribute("readonly")) {
      var token = document.querySelector(
        'input[name="__RequestVerificationToken"]',
      ).value;
      var formData = new FormData();
      formData.append("__RequestVerificationToken", token);
      formData.append("TodoList.TodoListId", input.dataset.listId);
      formData.append("TodoList.Name", input.value);
      console.log(formData.get("TodoList.TodoListId"));
      fetch("/App?handler=RenameCollectionList", {
        method: "POST",
        body: formData,
      }).then(function (response) {
        if (response.ok) {
          console.log("hoorayyyy");
        }
      });
      input.setAttribute("readonly", "");
    }
  });
  input.addEventListener("click", () => {
    fetch(
      `/App?handler=CollectionListItems&listId=${input.dataset.listId}`,
    )
      .then((response) => response.json())
      .then((items) => {
        var container = document.getElementById("list-items");
        container.innerHTML = "";
        items.forEach((item) => {
          var div = document.createElement("div");
          div.textContent = item.title;
          container.appendChild(div);
        });
      });
  });
});

var selectedListId = null;

function bindCollectionInputs() {
  var inputs = document.querySelectorAll(".editableUponDoubleClickInput");
  inputs.forEach(function (input) {
    input.addEventListener("dblclick", function () {
      input.removeAttribute("readonly");
    });

    input.addEventListener("blur", function () {
      if (!input.hasAttribute("readonly")) {
        var token = document.querySelector(
          'input[name="__RequestVerificationToken"]',
        ).value;
        var formData = new FormData();
        formData.append("__RequestVerificationToken", token);
        formData.append("TodoList.TodoListId", input.dataset.listId);
        formData.append("TodoList.Name", input.value);
        fetch("/App?handler=RenameCollectionList", {
          method: "POST",
          body: formData,
        });
        input.setAttribute("readonly", "");
      }
    });

    input.addEventListener("click", function () {
      document.querySelectorAll(".collection-list-item").forEach(function (el) {
        el.classList.remove("selected");
      });
      input.classList.add("selected");

      selectedListId = input.dataset.listId;
      document
        .getElementById("collection-add-task-btn")
        .classList.remove("hidden");

      fetch(
        "/App?handler=CollectionListItems&listId=" + input.dataset.listId,
      )
        .then(function (response) {
          return response.json();
        })
        .then(function (items) {
          var container = document.getElementById("list-items-scroll");
          container.innerHTML = "";
          items.forEach(function (item) {
            var div = document.createElement("div");
            div.className = "collection-list-item";
            div.textContent = item.title;
            container.appendChild(div);
          });
        });
    });
  });
}

function addTaskToSelectedList() {
  ShowOverlay("addItem");
  var select = document.querySelector("#content-addItem select");
  if (select && selectedListId) {
    select.value = selectedListId;
  }
}

document.addEventListener("DOMContentLoaded", function () {
  bindCollectionInputs();

  var addListForm = document.querySelector("#content-addList form");
  if (addListForm) {
    addListForm.addEventListener("submit", function (e) {
      e.preventDefault();
      var formData = new FormData(this);
      fetch("/App?handler=CreateCollectionList", {
        method: "POST",
        body: formData,
      }).then(function (response) {
        if (response.ok) {
          CloseOverlay();
          location.reload();
        }
      });
    });
  }
});

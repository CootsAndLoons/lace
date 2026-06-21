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
        fetch("/?handler=RenameCollectionList", {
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
        .getElementById("collection-box2-actions")
        .classList.remove("hidden");
      document
        .getElementById("collection-delete-list-btn")
        .classList.remove("hidden");

      fetch("/?handler=CollectionListItems&listId=" + input.dataset.listId)
        .then(function (response) {
          return response.json();
        })
        .then(function (items) {
          var container = document.getElementById("list-items-scroll");
          container.innerHTML = "";
          items.forEach(function (item) {
            var duration = item.duration
              ? " (" + item.duration.substring(0, 5) + ")"
              : "";
            var div = document.createElement("div");
            div.className = "collection-list-item collection-item-row";
            var span = document.createElement("span");
            span.textContent = item.title + duration;
            var btn = document.createElement("button");
            btn.className = "collection-item-delete hover-invert";
            btn.textContent = "×";
            btn.addEventListener("click", function (e) {
              e.stopPropagation();
              deleteCollectionItem(item.collectionItemId);
            });
            div.appendChild(span);
            div.appendChild(btn);
            container.appendChild(div);
          });
        });
    });
  });
}

function deleteSelectedList() {
  if (!selectedListId) return;

  var token = document.querySelector(
    'input[name="__RequestVerificationToken"]',
  ).value;
  var formData = new FormData();
  formData.append("__RequestVerificationToken", token);
  formData.append("listId", selectedListId);

  fetch("/?handler=DeleteCollectionList", {
    method: "POST",
    body: formData,
  }).then(function (response) {
    if (response.ok) {
      location.reload();
    }
  });
}

function deleteCollectionItem(id) {
  var token = document.querySelector(
    'input[name="__RequestVerificationToken"]',
  ).value;
  var formData = new FormData();
  formData.append("__RequestVerificationToken", token);
  formData.append("collectionItemId", id);

  fetch("/?handler=DeleteCollectionItem", {
    method: "POST",
    body: formData,
  }).then(function (response) {
    if (response.ok) {
      document
        .querySelector(
          '.collection-list-item[data-list-id="' + selectedListId + '"]',
        )
        .click();
    }
  });
}

function addCollectionItem() {
  document.getElementById("collectionItem-listId").value = selectedListId;
  ShowOverlay("addCollectionItem");
}

function applyCollection() {
  var date = calendar.getDate();
  var formatDate =
    date.getFullYear() +
    "-" +
    String(date.getMonth() + 1).padStart(2, "0") +
    "-" +
    String(date.getDate()).padStart(2, "0");

  var now = new Date();
  var today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
  var selectedDay = new Date(
    date.getFullYear(),
    date.getMonth(),
    date.getDate(),
  );

  if (selectedDay.getTime() < today.getTime()) {
    showToastMessage("Cannot schedule tasks for a past date.");
    return;
  }

  var startTime = prompt("Start time for scheduled items (e.g. 13:00), or leave empty for no times:");

  if (startTime && selectedDay.getTime() === today.getTime()) {
    var parts = startTime.split(":");
    var chosenMinutes = parseInt(parts[0], 10) * 60 + parseInt(parts[1], 10);
    var nowMinutes = now.getHours() * 60 + now.getMinutes();

    if (chosenMinutes < nowMinutes) {
      showToastMessage("Cannot schedule tasks in the past.");
      return;
    }
  }

  var token = document.querySelector(
    'input[name="__RequestVerificationToken"]',
  ).value;

  var formData = new FormData();
  formData.append("__RequestVerificationToken", token);
  formData.append("listId", selectedListId);
  formData.append("date", formatDate);
  if (startTime) {
    formData.append("startTime", startTime);
  }

  fetch("/?handler=ApplyCollection", {
    method: "POST",
    body: formData,
  }).then(function (response) {
    if (response.ok) {
      CloseOverlay();
      fetchTasks();
    }
  });
}

document.addEventListener("DOMContentLoaded", function () {
  bindCollectionInputs();

  var addListForm = document.querySelector("#content-addList form");
  if (addListForm) {
    addListForm.addEventListener("submit", function (e) {
      e.preventDefault();
      var formData = new FormData(this);
      fetch("/?handler=CreateCollectionList", {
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

  var addCollectionItemForm = document.querySelector(
    "#content-addCollectionItem form",
  );
  if (addCollectionItemForm) {
    addCollectionItemForm.addEventListener("submit", function (e) {
      e.preventDefault();
      var formData = new FormData(this);
      fetch("/?handler=CreateCollectionItem", {
        method: "POST",
        body: formData,
      }).then(function (response) {
        if (response.ok) {
          CloseOverlay();
          document
            .querySelector(
              '.collection-list-item[data-list-id="' + selectedListId + '"]',
            )
            .click();
          ShowOverlay("sidebar");
          ClearSelection();
          voiceInputWindow.classList.add("hidden");
          collectionsToggle.classList.add("selected");
          collectionsWindow.classList.remove("hidden");
        }
      });
    });
  }
});

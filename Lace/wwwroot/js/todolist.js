var currentDateEl;

function renderItems(items) {
  return items
    .map(function (item) {
      var statusClass = item.status === "Completed" ? "status-completed" : item.status === "PastDue" ? "status-pastdue" : "status-pending";
      return '<div class="todolist-item hover-invert" data-id="' + item.todoTaskId + '">' + "<p>" + item.title + "</p>" + '<div class="todolist-status">' + '<span class="status-light ' + statusClass + '"></span>' + "<p>" + item.status + "</p>" + "</div>" + "</div>";
    })
    .join("");
}

async function fetchTasks() {
  var date = calendar.getDate();
  var formatDate = date.getFullYear() + "-" + String(date.getMonth() + 1).padStart(2, "0") + "-" + String(date.getDate()).padStart(2, "0");

  var response = await fetch("/App?handler=TasksForList&date=" + formatDate);
  var items = await response.json();

  var pastdue = items.filter(function (i) {
    return i.status === "PastDue";
  });
  var pending = items.filter(function (i) {
    return i.status === "Pending";
  });
  var completed = items.filter(function (i) {
    return i.status === "Completed";
  });

  document.getElementById("todolist-items-pastdue").innerHTML = renderItems(pastdue);
  document.getElementById("todolist-items-pending").innerHTML = renderItems(pending);
  document.getElementById("todolist-items-complete").innerHTML = renderItems(completed);

  calendar.removeAllEvents();
  items.forEach(function (item) {
    if (item.startTime && item.dueTime && item.dueDate) {
      calendar.addEvent({
        id: item.todoTaskId,
        title: item.title,
        start: item.dueDate + "T" + item.startTime,
        end: item.dueDate + "T" + item.dueTime,
      });
    }
  });
}

async function toggleStatus(id) {
  var token = document.querySelector('input[name="__RequestVerificationToken"]').value;
  var response = await fetch("/App?handler=ToggleStatus&todoTaskId=" + id, {
    method: "POST",
    headers: {
      RequestVerificationToken: token,
    },
  });
  if (response.ok) {
    fetchTasks();
  }
}

function updateDateLabel() {
  if (currentDateEl) {
    currentDateEl.textContent = calendar.getDate().toLocaleDateString();
  }
}

document.addEventListener("DOMContentLoaded", function () {
  currentDateEl = document.getElementById("current-date");

  updateDateLabel();

  document.querySelectorAll(".collapsible").forEach(function (el) {
    el.classList.add("active");
    el.nextElementSibling.style.display = "block";
  });

  document.getElementById("todolist-items").addEventListener("click", function (e) {
    var collapsible = e.target.closest(".collapsible");
    if (collapsible) {
      collapsible.classList.toggle("active");
      var path = collapsible.querySelector("svg path");
      path.setAttribute("d", collapsible.classList.contains("active") ? "m6 9 6 6 6-6" : "m9 18 6-6-6-6");
      var content = collapsible.nextElementSibling;
      content.style.display = content.style.display === "block" ? "none" : "block";
      return;
    }

    var item = e.target.closest(".todolist-item");
    if (!item) return;
    toggleStatus(item.dataset.id);
  });

  document.querySelector("#content-addItem form").addEventListener("submit", function (e) {
    e.preventDefault();
    var formData = new FormData(this);
    fetch("/App?handler=CreateTask", {
      method: "POST",
      body: formData,
    }).then(function (response) {
      if (response.ok) {
        CloseOverlay();
        fetchTasks();
      }
    });
  });
});

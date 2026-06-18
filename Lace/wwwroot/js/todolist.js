var currentDateEl;

function showToastMessage(message) {
  var existing = document.querySelector(".toast-container");
  if (existing) existing.remove();

  var container = document.createElement("div");
  container.className = "toast-container";
  container.innerHTML =
    '<p class="toast-message">' +
    message +
    "</p>" +
    '<button class="toast-close">&times;</button>';
  document.body.appendChild(container);

  var closeBtn = container.querySelector(".toast-close");
  var timer;

  function hide() {
    clearTimeout(timer);
    container.style.visibility = "hidden";
    container.style.opacity = 0;
    container.style.transform = "translateX(20px)";
  }

  closeBtn.addEventListener("click", hide);
  container.style.visibility = "visible";
  container.style.opacity = 1;
  container.style.transform = "translateX(0)";
  timer = setTimeout(hide, 3000);
}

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

    var dateInput = this.querySelector('input[name="TodoItem.DueDate"]');
    var startInput = this.querySelector('input[name="TodoItem.StartTime"]');
    var endInput = this.querySelector('input[name="TodoItem.DueTime"]');

    if (dateInput.value) {
      var now = new Date();
      var today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
      var picked = new Date(dateInput.value + "T00:00:00");

      if (picked.getTime() < today.getTime()) {
        showToastMessage("Cannot schedule tasks for a past date.");
        return;
      }

      if (startInput.value && picked.getTime() === today.getTime()) {
        var parts = startInput.value.split(":");
        var chosenMinutes = parseInt(parts[0], 10) * 60 + parseInt(parts[1], 10);
        var nowMinutes = now.getHours() * 60 + now.getMinutes();
        if (chosenMinutes < nowMinutes) {
          showToastMessage("Cannot schedule tasks in the past.");
          return;
        }
      }
    }

    if (startInput.value && endInput.value && endInput.value <= startInput.value) {
      showToastMessage("End time must be after start time.");
      return;
    }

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

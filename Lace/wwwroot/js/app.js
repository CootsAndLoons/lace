function ShowOverlay(itemType) {
  document.getElementById("content-" + itemType).classList.remove("hidden");
  document.getElementById("overlay").classList.remove("hidden");
}

function CloseOverlay() {
  document
    .querySelectorAll(".overlay-content")
    .forEach((el) => el.classList.add("hidden"));
  document.getElementById("overlay").classList.add("hidden");
}

document.addEventListener("contextmenu", function (e) {
  e.preventDefault();
  ShowOverlay("options");
});

document.getElementById("overlay").addEventListener("click", function (e) {
  if (e.target === this) CloseOverlay();
});

document
  .querySelector("#content-addItem form")
  .addEventListener("submit", function (e) {
    e.preventDefault();
    var formData = new FormData(this);
    fetch("/App?handler=CreateTask", {
      method: "POST",
      body: formData,
    }).then(function (response) {
      if (response.ok) {
        CloseOverlay();
      }
    });
  });

document.addEventListener("DOMContentLoaded", function () {
  var calendarEl = document.getElementById("calendar");
  var calendar = new FullCalendar.Calendar(calendarEl, {
    initialView: "timeGridDay",
    headerToolbar: { center: "timeGridDay,dayGridWeek,dayGridMonth" },
    dateClick: function (info) {
      alert(info.date);
    },
  });
  calendar.render();
});

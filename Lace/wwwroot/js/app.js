var calendar;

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

document.addEventListener("DOMContentLoaded", function () {
  var calendarEl = document.getElementById("calendar");
  calendar = new FullCalendar.Calendar(calendarEl, {
    initialView: "timeGridDay",
    headerToolbar: false,
    dateClick: function (info) {
      alert(info.date);
    },
  });
  calendar.render();
});

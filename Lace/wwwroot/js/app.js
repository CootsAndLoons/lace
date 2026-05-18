function ShowOverlay() {
  document.getElementById("overlay").classList.remove("hidden");
}

function CloseOverlay() {
  document.getElementById("overlay").classList.add("hidden");
}
/*
document.addEventListener("contextmenu", function (e) {
  e.preventDefault();
  ShowOverlay();
});
*/
document.getElementById("overlay").addEventListener("click", function (e) {
  if (e.target === this) CloseOverlay();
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

var collectionsToggle = document.getElementById("collections-toggle");
var voiceInputToggle = document.getElementById("voice-input-toggle");
var settingsToggle = document.getElementById("settings-toggle");

var collectionsWindow = document.getElementById("content-collections");
var settingsWindow = document.getElementById("content-settings");

function ShowOverlay(mode) {
  var overlay = document.getElementById("overlay");
  var sidebar = document.getElementById("overlay-sidebar");

  document.querySelectorAll(".overlay-content").forEach((el) => el.classList.add("hidden"));

  if (mode === "addItem") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addItem").classList.remove("hidden");
  } else if (mode === "addList") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addList").classList.remove("hidden");
  } else if (mode === "addCollectionItem") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addCollectionItem").classList.remove("hidden");
  } else {
    sidebar.classList.remove("hidden");
    ClearSelection();
    voiceInputToggle.classList.add("selected");
  }

  overlay.classList.remove("hidden");
}

function CloseOverlay() {
  document.getElementById("overlay-sidebar").classList.add("hidden");
  document.querySelectorAll(".overlay-content").forEach((el) => el.classList.add("hidden"));
  document.getElementById("overlay").classList.add("hidden");
}

document.addEventListener("contextmenu", function (e) {
  e.preventDefault();
  ShowOverlay("sidebar");
});

document.getElementById("overlay").addEventListener("click", function (e) {
  if (e.target === this) CloseOverlay();
});

collectionsToggle.addEventListener("click", function () {
  ClearSelection();
  collectionsToggle.classList.add("selected");
  settingsWindow.classList.add("hidden");
  collectionsWindow.classList.remove("hidden");
});

settingsToggle.addEventListener("click", function () {
  ClearSelection();
  settingsToggle.classList.add("selected");
  collectionsWindow.classList.add("hidden");
  settingsWindow.classList.remove("hidden");
});

function ClearSelection() {
  collectionsToggle.classList.remove("selected");
  voiceInputToggle.classList.remove("selected");
  settingsToggle.classList.remove("selected");
}

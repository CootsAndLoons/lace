var collectionsToggle = document.getElementById("collections-toggle");
var collectionsWindow = document.getElementById("content-collections");
var settingsToggle = document.getElementById("settings-toggle");
var settingsWindow = document.getElementById("content-settings");

collectionsToggle.addEventListener("click", function () {
  settingsWindow.classList.add("hidden");
  collectionsWindow.classList.remove("hidden");
});

settingsToggle.addEventListener("click", function () {
  collectionsWindow.classList.add("hidden");
  settingsWindow.classList.remove("hidden");
});

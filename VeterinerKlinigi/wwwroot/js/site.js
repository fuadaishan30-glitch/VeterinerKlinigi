// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Veteriner Kliniği - Site Scripts
console.log("🐾 Veteriner Kliniği hazır!");

// Sayfa yüklendiğinde tarih alanına bugünü varsayılan yap
document.addEventListener("DOMContentLoaded", function () {
    var tarihInput = document.getElementById("tarih");
    if (tarihInput && !tarihInput.value) {
        var bugun = new Date().toISOString().split("T")[0];
        tarihInput.min = bugun;
    }
});
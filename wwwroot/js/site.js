// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


$(".item-head").on("click", function () {
    if ($(this).next().attr("style") == "display: none;") {
        $(".item-head").next().hide();
        $(this).next().show();
    }
    else {
        $(".item-head").next().hide();
    }   
});

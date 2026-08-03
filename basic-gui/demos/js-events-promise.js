// js revision 29/07
// events, promise, closure. just practicing with simple examples.

// --- events ---
// better to use addEventListener than onclick inside html
function showMsg() {
    alert("button clicked");
}

var btn = document.getElementById("btn");
if (btn) {
    btn.addEventListener("click", showMsg);
}

// event bubbling - click on the box also triggers parent
var parent = document.getElementById("parentDiv");
if (parent) {
    parent.addEventListener("click", function () {
        console.log("parent div clicked");
    });
}

// --- promise ---
// promise is like saying "i will give you the result later"
function getData() {
    return new Promise(function (resolve, reject) {
        setTimeout(function () {
            resolve("data is here");
        }, 1000);
    });
}

getData().then(function (res) {
    console.log(res);
});

// reject example - when something fails
function getData2(ok) {
    return new Promise(function (resolve, reject) {
        if (ok) {
            resolve("success");
        } else {
            reject("something went wrong");
        }
    });
}

getData2(false)
    .then(function (res) {
        console.log(res);
    })
    .catch(function (err) {
        console.log("error:", err);
    });

// --- closure ---
// inner function remembers the outer variable even after outer runs
function counter() {
    var count = 0;
    return function () {
        count++;
        console.log(count);
    };
}

var c = counter();
c(); // 1
c(); // 2
c(); // 3
// js revision 29/07
// events, promise, closure. just practicing with simple examples.
// (13/08 - renamed to match the gui guidelines doc: PascalCase functions,
// full-word camelCase variables, no abbreviations like "btn"/"c")

// --- events ---
// better to use addEventListener than onclick inside html
function ShowMsg() {
    alert("button clicked");
}

var submitButton = document.getElementById("btn");
if (submitButton) {
    submitButton.addEventListener("click", ShowMsg);
}

// event bubbling - click on the box also triggers parent
var parentContainer = document.getElementById("parentDiv");
if (parentContainer) {
    parentContainer.addEventListener("click", function () {
        console.log("parent div clicked");
    });
}

// --- promise ---
// promise is like saying "i will give you the result later"
function GetData() {
    return new Promise(function (resolve, reject) {
        setTimeout(function () {
            resolve("data is here");
        }, 1000);
    });
}

GetData().then(function (res) {
    console.log(res);
});

// reject example - when something fails. isSuccessful gets the is- prefix
// since it's a boolean, per the naming rules doc.
function TryGetData(isSuccessful) {
    return new Promise(function (resolve, reject) {
        if (isSuccessful) {
            resolve("success");
        } else {
            reject("something went wrong");
        }
    });
}

TryGetData(false)
    .then(function (res) {
        console.log(res);
    })
    .catch(function (err) {
        console.log("error:", err);
    });

// --- closure ---
// inner function remembers the outer variable even after outer runs
function Counter() {
    var count = 0;
    return function () {
        count++;
        console.log(count);
    };
}

var incrementCounter = Counter();
incrementCounter(); // 1
incrementCounter(); // 2
incrementCounter(); // 3

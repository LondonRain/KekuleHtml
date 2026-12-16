// the copy button of the research focus hands the plain-text twin of the section to the clipboard. the twin sits off-screen
// in a textarea, written together with the section, so this script only has to copy it. afterwards the button shows a check
// mark for a second. with a place of birth there is a second twin for the births only, and the switch picks one of the two.

const focusCopyButton = document.getElementById('focusCopyButton');
const focusCopySource = document.getElementById('focusCopySource');
const focusCopyBirthSource = document.getElementById('focusCopyBirthSource');
const focusBirthSwitch = document.getElementById('focusBirthSwitch');

focusCopyButton.addEventListener('click', function()
{
    const source = focusBirthSwitch && focusBirthSwitch.checked ? focusCopyBirthSource : focusCopySource;

    if (navigator.clipboard && navigator.clipboard.writeText)
        navigator.clipboard.writeText(source.value).then(showFocusCopied, function() { copyFocusFallback(source); });
    else
        copyFocusFallback(source);
});

// navigator.clipboard needs a secure context and can be refused for a page opened via file://,
// which is the normal case for this document. execCommand is deprecated but still works there
// as long as the call originates from a user gesture - the click on this button is one.
function copyFocusFallback(source)
{
    source.select();

    if (document.execCommand('copy'))
        showFocusCopied();

    // a failure stays silent on purpose: nothing was copied, and nothing is reported
}

// the class alone switches the icon and its colour, see the copyIconDone rules
function showFocusCopied()
{
    focusCopyButton.classList.add('copied');

    setTimeout(function()
    {
        focusCopyButton.classList.remove('copied');
    }, 1000);
}

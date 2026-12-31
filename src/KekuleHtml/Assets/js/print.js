// the print button of a section marks the section and the body, the print stylesheet then hides everything else.
// ctrl+p marks nothing, so it keeps printing the whole document. so does the print button of the main heading,
// which is not inside any section.

// sections that have to prepare themselves for paper register here, keyed by their id:
// prepare(done) calls done() once the section is ready, restore() undoes the preparation after printing.
const sectionPrintHooks = {};

// the section currently being printed, null otherwise
let printedSection = null;

document.addEventListener('click', function(e)
{
    const button = e.target.closest('.printButton');

    // a second click while a section is still being prepared is ignored
    if (!button || printedSection)
        return;

    // the button of the main heading: the whole document, just like ctrl+p
    if (!button.closest('section'))
    {
        window.print();
        return;
    }

    printedSection = button.closest('section');
    printedSection.classList.add('printTarget');

    // a generation is nested in the ancestor list, which therefore has to stay visible itself
    printedSection.parentElement.closest('section')?.classList.add('printTargetParent');

    document.body.classList.add('printSection');

    // the main heading names the starting person, which only matters on printed generations
    if (printedSection.closest('#ancestorList'))
        document.body.classList.add('printTitle');

    const hooks = sectionPrintHooks[printedSection.id];

    if (hooks)
        hooks.prepare(function() { window.print(); });
    else
        window.print();
});

// fired after printing as well as after cancelling the dialog
window.addEventListener('afterprint', function()
{
    if (!printedSection)
        return;

    sectionPrintHooks[printedSection.id]?.restore();

    document.body.classList.remove('printSection', 'printTitle');
    printedSection.parentElement.closest('section')?.classList.remove('printTargetParent');
    printedSection.classList.remove('printTarget');

    printedSection = null;
});

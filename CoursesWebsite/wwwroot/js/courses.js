
(() => {
"use strict";
const input = document.getElementById("courseSearch");
const categorySelect = document.getElementById("categoryFilter");
const cards = [...document.querySelectorAll(".course-card")];
const empty = document.getElementById("noResults");
if (input && cards.length) {
 const filter = () => {
  const q = input.value.trim().toLowerCase();
  const category = categorySelect ? categorySelect.value : "";
  let count = 0;
  cards.forEach(card => {
   const text = [card.dataset.title,card.dataset.instructor,card.dataset.category].join(" ").toLowerCase();
   card.hidden = !text.includes(q) || (category && card.dataset.category !== category);
   if (!card.hidden) count++;
  });
  if (empty) empty.hidden = count !== 0;
 };
 input.addEventListener("input",filter);
 if (categorySelect) categorySelect.addEventListener("change",filter);
 filter();
}
document.addEventListener("click",e => {
 const button = e.target.closest(".delete-btn");
 if (!button) return;
 if (!window.confirm('Are you sure you want to delete "'+(button.dataset.title || "this course")+'"? This action cannot be undone.')) {
  e.preventDefault(); e.stopImmediatePropagation();
 }
},true);
document.querySelectorAll("form.course-form").forEach(form => {
 form.addEventListener("submit",e => {
  let valid = true;
  const field = name => form.querySelector('[name="'+name+'"]') || form.querySelector("#"+name);
  const error = (name,message) => {
   const el = form.querySelector('.field-error[data-for="'+name+'"]');
   const control = field(name);
   if (el) { el.textContent = message; el.hidden = !message; }
   if (control) {
    control.classList.toggle("is-invalid",!!message);
    if (message) control.setAttribute("aria-invalid","true");
    else control.removeAttribute("aria-invalid");
   }
   if (message) valid = false;
  };
  ["Title","Instructor","Price","DurationHours"].forEach(n => {
   const el = form.querySelector('.field-error[data-for="'+n+'"]');
   if (el) { el.textContent=""; el.hidden=true; }
   const control=field(n);
   if (control) { control.classList.remove("is-invalid"); control.removeAttribute("aria-invalid"); }
  });
  const title=field("Title"), instructor=field("Instructor"), price=field("Price"), duration=field("DurationHours");
  if (title && !title.value.trim()) error("Title","Title is required.");
  if (instructor && !instructor.value.trim()) error("Instructor","Instructor is required.");
  if (price && (price.value.trim()==="" || !Number.isFinite(Number(price.value)) || Number(price.value)<0))
   error("Price","Enter a valid price greater than or equal to 0.");
  if (duration && (duration.value.trim()==="" || !Number.isInteger(Number(duration.value)) || Number(duration.value)<1))
   error("DurationHours","Duration must be a whole number of at least 1 hour.");
  if (!valid) {
   e.preventDefault();
   const first=form.querySelector('[aria-invalid="true"]');
   if (first) first.focus();
  }
 });
});
})();


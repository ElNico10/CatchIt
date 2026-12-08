// CatchIt page behaviour. Everything here is an extra: every page works without script.
"use strict";

// ---------- price chart ----------
// On a narrow screen the chart scrolls sideways; start at the right, where today's price is.
document.querySelectorAll(".chart-scroll").forEach((el) => { el.scrollLeft = el.scrollWidth; });

// Hover read-out.
// The SVG carries its points as [x, y, "price", "date"] in viewBox units (see ChartSvg.cs).
document.querySelectorAll(".chart-figure").forEach((figure) => {
  const svg = figure.querySelector("svg.chart");
  const tip = figure.querySelector(".chart-tip");
  if (!svg || !tip) return;
  const points = JSON.parse(svg.dataset.points || "[]");
  const cursor = svg.querySelector(".chart-cursor");
  const dot = svg.querySelector(".chart-dot");
  const box = svg.viewBox.baseVal;

  const show = (clientX) => {
    if (points.length === 0) return;
    const rect = svg.getBoundingClientRect();
    const x = ((clientX - rect.left) * box.width) / rect.width;
    // Nearest sample by x; the points are in date order.
    let best = points[0];
    for (const p of points) if (Math.abs(p[0] - x) < Math.abs(best[0] - x)) best = p;
    cursor.setAttribute("x1", best[0]);
    cursor.setAttribute("x2", best[0]);
    dot.setAttribute("cx", best[0]);
    dot.setAttribute("cy", best[1]);
    cursor.setAttribute("visibility", "visible");
    dot.setAttribute("visibility", "visible");
    tip.replaceChildren();
    const price = document.createElement("b");
    price.textContent = best[2];
    tip.append(price, best[3]);
    const figureRect = figure.getBoundingClientRect();
    const left = rect.left - figureRect.left + (best[0] * rect.width) / box.width;
    // Keep the read-out inside the figure near either edge.
    const half = tip.offsetWidth / 2 || 50;
    tip.style.left = Math.min(Math.max(left, half), figureRect.width - half) + "px";
    tip.style.top = rect.top - figureRect.top + (best[1] * rect.height) / box.height + "px";
    tip.hidden = false;
  };
  const hide = () => {
    tip.hidden = true;
    cursor.setAttribute("visibility", "hidden");
    dot.setAttribute("visibility", "hidden");
  };

  svg.addEventListener("pointermove", (e) => show(e.clientX));
  svg.addEventListener("pointerdown", (e) => show(e.clientX));
  svg.addEventListener("pointerleave", hide);
});

// ---------- as-you-type search suggestions ----------
// The input is an ARIA combobox: arrow keys move through the list, Enter opens the highlighted product,
// and Enter with nothing highlighted submits the normal search.
(() => {
  const input = document.getElementById("q");
  const list = document.getElementById("suggest");
  if (!input || !list) return;
  let items = [];
  let active = -1;
  let timer = 0;
  let controller = null;

  const close = () => {
    items = [];
    active = -1;
    list.hidden = true;
    list.replaceChildren();
    input.setAttribute("aria-expanded", "false");
    input.removeAttribute("aria-activedescendant");
  };

  const highlight = (index) => {
    active = index;
    [...list.children].forEach((li, i) => li.setAttribute("aria-selected", String(i === index)));
    if (index >= 0) input.setAttribute("aria-activedescendant", list.children[index].id);
    else input.removeAttribute("aria-activedescendant");
  };

  const render = () => {
    list.replaceChildren();
    items.forEach((item, i) => {
      const li = document.createElement("li");
      li.id = "suggest-" + i;
      li.setAttribute("role", "option");
      li.setAttribute("aria-selected", "false");
      const left = document.createElement("div");
      left.style.minWidth = "0";
      const name = document.createElement("div");
      name.className = "s-name";
      name.textContent = item.name;
      const meta = document.createElement("div");
      meta.className = "s-meta";
      meta.textContent = item.brand + " · cheapest at " + item.market;
      left.append(name, meta);
      const price = document.createElement("div");
      price.className = "s-price";
      price.textContent = item.price;
      li.append(left, price);
      // mousedown, not click, so the input's blur does not close the list first.
      li.addEventListener("mousedown", (e) => {
        e.preventDefault();
        location.href = item.url;
      });
      list.append(li);
    });
    const open = items.length > 0;
    list.hidden = !open;
    input.setAttribute("aria-expanded", String(open));
    active = -1;
  };

  const load = async () => {
    const text = input.value.trim();
    if (text.length < 2) return close();
    controller?.abort();
    controller = new AbortController();
    try {
      const response = await fetch("/suggest?q=" + encodeURIComponent(text), { signal: controller.signal });
      if (!response.ok) return close();
      items = await response.json();
      render();
    } catch (e) {
      if (e.name !== "AbortError") close();
    }
  };

  input.addEventListener("input", () => {
    clearTimeout(timer);
    timer = setTimeout(load, 140);
  });
  input.addEventListener("keydown", (e) => {
    if (list.hidden) return;
    if (e.key === "ArrowDown") { e.preventDefault(); highlight((active + 1) % items.length); }
    else if (e.key === "ArrowUp") { e.preventDefault(); highlight(active <= 0 ? items.length - 1 : active - 1); }
    else if (e.key === "Escape") close();
    else if (e.key === "Enter" && active >= 0) { e.preventDefault(); location.href = items[active].url; }
  });
  input.addEventListener("blur", () => setTimeout(close, 100));
})();

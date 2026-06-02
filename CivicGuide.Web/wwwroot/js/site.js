const searchInputs = document.querySelectorAll('input[type="search"]');

searchInputs.forEach((input) => {
  input.addEventListener("input", () => {
    input.dataset.hasValue = input.value.trim().length > 0 ? "true" : "false";
  });
});

const autocompleteInputs = document.querySelectorAll("[data-autocomplete-url]");

autocompleteInputs.forEach((input) => {
  const list = document.getElementById(input.getAttribute("aria-controls"));
  let activeIndex = -1;
  let debounceId;
  let suggestions = [];

  if (!list) {
    return;
  }

  const clearSuggestions = () => {
    suggestions = [];
    activeIndex = -1;
    list.innerHTML = "";
    input.setAttribute("aria-expanded", "false");
  };

  const setActive = (index) => {
    activeIndex = index;
    list.querySelectorAll(".autocomplete-option").forEach((option, optionIndex) => {
      option.dataset.active = optionIndex === activeIndex ? "true" : "false";
    });
  };

  const chooseSuggestion = (suggestion) => {
    input.value = suggestion.label;
    input.dataset.hasValue = "true";
    clearSuggestions();
    input.form?.requestSubmit();
  };

  const renderSuggestions = (items) => {
    list.innerHTML = "";
    suggestions = items;
    activeIndex = -1;

    if (items.length === 0) {
      input.setAttribute("aria-expanded", "false");
      return;
    }

    items.forEach((item, index) => {
      const button = document.createElement("button");
      const label = document.createElement("span");
      const meta = document.createElement("small");

      button.type = "button";
      button.className = "autocomplete-option";
      button.setAttribute("role", "option");
      label.textContent = item.label;
      meta.textContent = `${item.type}${item.category ? ` · ${item.category}` : ""}`;
      button.append(label, meta);
      button.addEventListener("mousedown", (event) => {
        event.preventDefault();
        chooseSuggestion(item);
      });
      button.addEventListener("mouseenter", () => setActive(index));
      list.appendChild(button);
    });

    input.setAttribute("aria-expanded", "true");
  };

  input.addEventListener("input", () => {
    window.clearTimeout(debounceId);
    const query = input.value.trim();

    if (query.length < 2) {
      clearSuggestions();
      return;
    }

    debounceId = window.setTimeout(async () => {
      const url = new URL(input.dataset.autocompleteUrl, window.location.origin);
      url.searchParams.set("q", query);

      try {
        const response = await fetch(url, {
          headers: { Accept: "application/json" }
        });

        if (!response.ok) {
          clearSuggestions();
          return;
        }

        renderSuggestions(await response.json());
      } catch {
        clearSuggestions();
      }
    }, 180);
  });

  input.addEventListener("keydown", (event) => {
    if (suggestions.length === 0) {
      return;
    }

    if (event.key === "ArrowDown") {
      event.preventDefault();
      setActive((activeIndex + 1) % suggestions.length);
    }

    if (event.key === "ArrowUp") {
      event.preventDefault();
      setActive(activeIndex <= 0 ? suggestions.length - 1 : activeIndex - 1);
    }

    if (event.key === "Enter" && activeIndex >= 0) {
      event.preventDefault();
      chooseSuggestion(suggestions[activeIndex]);
    }

    if (event.key === "Escape") {
      clearSuggestions();
    }
  });

  input.addEventListener("blur", () => {
    window.setTimeout(clearSuggestions, 120);
  });
});

const revealTargets = document.querySelectorAll(
  ".section-heading, .metric-strip > div, .procedure-card, .office-card, .panel, .updates-list article, .admin-table-shell, .auth-card, .feature-list > div, .empty-state"
);

if ("IntersectionObserver" in window) {
  const revealObserver = new IntersectionObserver(
    (entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("is-visible");
          revealObserver.unobserve(entry.target);
        }
      });
    },
    { threshold: 0.12 }
  );

  revealTargets.forEach((element, index) => {
    element.classList.add("reveal-on-scroll");
    element.style.setProperty("--reveal-delay", `${Math.min(index % 6, 5) * 55}ms`);
    revealObserver.observe(element);
  });
} else {
  revealTargets.forEach((element) => element.classList.add("is-visible"));
}

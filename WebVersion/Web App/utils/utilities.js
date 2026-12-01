function showMessage(message, type = "success") {
  const divMessage = document.createElement("div");
  divMessage.classList.add("message", `${type}-message`);

  const icon = document.createElement("span");
  icon.textContent = type === "success" ? "✅" : "❌";

  const messageElement = document.createElement("p");
  messageElement.textContent = message;

  divMessage.appendChild(icon);
  divMessage.appendChild(messageElement);

  document.body.appendChild(divMessage);

  // Remove with fadeOut AFTER delay
  setTimeout(() => {
    divMessage.style.animation = "fadeOut 0.3s ease";

    setTimeout(() => {
      divMessage.remove();
    }, 300);
  }, 4000);
}

function confirmModal(modalTitle, modalMessage) {
  return new Promise((resolve) => {
    const overlay = document.createElement("div");
    overlay.classList.add("modal-overlay");

    const modal = document.createElement("div");
    modal.classList.add("modal");

    const title = document.createElement("h2");
    title.textContent = modalTitle;

    const message = document.createElement("p");
    message.textContent = modalMessage;

    const modalBtns = document.createElement("div");
    modalBtns.classList.add("confirmation-modal-buttons");

    const confirmBtn = document.createElement("button");
    confirmBtn.textContent = "Confirm";
    confirmBtn.type = "button";

    const cancelBtn = document.createElement("button");
    cancelBtn.textContent = "Cancel";
    cancelBtn.type = "button";

    modalBtns.append(confirmBtn, cancelBtn);
    modal.append(title, message, modalBtns);
    overlay.appendChild(modal);

    document.body.appendChild(overlay);

    const closeModal = (result) => {
      overlay.remove();
      resolve(result);
    };

    confirmBtn.addEventListener("click", () => closeModal(true));

    cancelBtn.addEventListener("click", () => closeModal(false));
  });
}

async function renderFooter(container) {
  const footer = document.createElement("div");
  footer.className = "footer";

  const info = document.createElement("div");
  info.className = "footer-info";
  info.textContent = "© 2026 OrderManager. All rights reserved.";

  footer.appendChild(info);
  container.appendChild(footer);
}

async function showLoading(container) {
  if (container.querySelector(".loading-overlay")) return;

  const overlay = document.createElement("div");
  overlay.classList.add("loading-overlay");

  const spinner = document.createElement("div");
  spinner.classList.add("loading-spinner");

  overlay.appendChild(spinner);
  container.appendChild(overlay);
}

async function hideLoading(container) {
  const overlay = container.querySelector(".loading-overlay");

  if (overlay) {
    overlay.remove();
  }
}

export { showMessage, confirmModal, renderFooter, showLoading, hideLoading };

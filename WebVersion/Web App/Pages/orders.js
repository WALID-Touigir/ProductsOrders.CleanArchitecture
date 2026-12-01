import {
  getOrdersSummary,
  getAllOrders,
  getMyOrders,
  getOrder,
  updateOrder,
  deleteOrder,
  addNewOrder,
} from "../services/orderService.js";

import {
  renderOrdersTable,
  renderHeader,
  addUpdateOrderModal,
  openOrderMobileActionsModal,
} from "../UI/orderUI.js";

import { getUserRole } from "../services/authService.js";

import { store } from "../State/store.js";
import {
  showMessage,
  confirmModal,
  renderFooter,
  showLoading,
  hideLoading,
} from "../Utils/utilities.js";

const header = document.createElement("div");
const ordersTable = document.createElement("div");
const footer = document.createElement("div");

function isAdmin() {
  let role = getUserRole();
  if (role) return role.toLowerCase() === "admin";
  return false;
}

async function renderOrders(app = store.UI.app) {
  app.innerHTML = "";

  header.innerHTML = "";
  ordersTable.innerHTML = "";
  footer.innerHTML = "";
  renderFooter(footer);
  app.appendChild(header);
  app.appendChild(ordersTable);
  app.appendChild(footer);
  await initOrders();
}

async function initOrders(app = store.UI.app) {
  let loader = document.createElement("div");
  showLoading(loader);
  app.appendChild(loader);

  try {
    let response = await getOrdersSummary();
    if (!response.success) {
      showMessage(
        "There is no Information to display due to: " + response.error ?? "No data",
        "error"
      );
    } else {
      renderHeader(header, response.data, isAdmin());
    }

    if (isAdmin()) response = await getAllOrders();
    else response = await getMyOrders();

    if (!response.success) {
      showMessage(
        "There is no Information to display due to: " + response.error ?? "No data",
        "error"
      );
    } else {
      renderOrdersTable(ordersTable, response.data, isAdmin());
    }
  } finally {
    hideLoading(loader);
    loader.remove();
  }
}

async function setupGlobalEventListeners() {
  document.addEventListener("click", (e) => {
    if (
      e.target.classList.contains("orders-header-btn") ||
      e.target.classList.contains("orders-header-mobileBtn")
    ) {
      openAddUpdateOrderModal();
    }
  });

  // Table Global Actions (Edit, Delete)
  ordersTable.addEventListener("click", async (e) => {
    const target = e.target;

    const row = target.closest("tr");
    if (!row || !row.dataset.id) return;
    const orderID = row.dataset.id;

    // Mobile Actions Modal (⋮ button)
    if (target.closest(".orders-mobileActions")) {
      let response = await getOrder(orderID);
      if (!response.success) {
        showMessage("Opening Order Actions Failed!", "error");
        return;
      }

      const modal = openOrderMobileActionsModal(
        response.data.id,
        response.data.productInfo.name,
        response.data.quantity
      );

      document.body.appendChild(modal.overlay);

      // Close on overlay click
      modal.overlay.addEventListener("click", (e) => {
        if (e.target === modal.overlay) modal.overlay.remove();
      });

      // Edit button inside mobile modal
      modal.actionsContainer.querySelector(".edit-order-btn").addEventListener("click", async () => {
        modal.overlay.remove();
        openAddUpdateOrderModal(response.data);
      });

      // Delete button inside mobile modal
      modal.actionsContainer.querySelector(".delete-order-btn").addEventListener("click", async () => {
        modal.overlay.remove();

        const confirmed = await confirmModal(
          "Deleting Order",
          `Are you sure you want to delete Order with ID = ${orderID} ?`
        );
        if (!confirmed) return;

        const result = await deleteOrder(orderID);
        if (!result.success) {
          showMessage("Deleting Order Failed!", "error");
          return;
        }

        showMessage("Order Deleted Successfully!", "success");
        await initOrders();
      });

      return; // stop here, don't fall through to table edit/delete
    }

    // Edit button in table row
    if (target.closest(".edit-order-btn")) {
      let response = await getOrder(orderID);
      if (!response.success) {
        showMessage("Opening Order Failed!", "error");
        return;
      }
      openAddUpdateOrderModal(response.data);
    }

    // Delete button in table row
    if (target.closest(".delete-order-btn")) {
      const confirmed = await confirmModal(
        "Deleting Order",
        `Are you sure you want to delete Order with ID = ${orderID} ?`
      );
      if (!confirmed) return;

      const result = await deleteOrder(orderID);
      if (!result.success) {
        showMessage("Deleting Order Failed!", "error");
        return;
      }

      showMessage("Order Deleted Successfully!", "success");
      await initOrders();
    }
  });
}

async function openAddUpdateOrderModal(orderInfo) {
  const modal = addUpdateOrderModal(orderInfo);
  document.body.appendChild(modal.overlay);

  // Close
  modal.cancelBtn.addEventListener("click", () => {
    modal.overlay.remove();
  });

  modal.overlay.addEventListener("click", (e) => {
    if (e.target === modal.overlay) modal.overlay.remove();
  });

  // Submit
  modal.submitBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    const isUpdate = modal.isUpdate;

    const order = {
      id: isUpdate ? orderInfo.id : undefined,
      userID: 0,
      productID: modal.inputs.productIdInput.value,
      quantity: modal.inputs.quantityInput.value,
      orderDate: modal.inputs.dateInput.value,
    };

    const loader = document.createElement("div");
    showLoading(loader);
    document.body.appendChild(loader);

    await new Promise(requestAnimationFrame);

    let response;
    if (isUpdate) {
      response = await updateOrder(order);
    } else {
      response = await addNewOrder(order);
    }

    hideLoading(loader);
    loader.remove();

    if (!response.success) {
      showMessage(
        (isUpdate ? "Failed to update order: " : "Failed to add order: ") + response.error,
        "error"
      );
      return;
    }

    showMessage(
      isUpdate
        ? "Order updated successfully!"
        : `Order added successfully, with ID = ${response.data.id}`,
      "success"
    );

    modal.overlay.remove();
    initOrders();
  });
}

setupGlobalEventListeners();

export { renderOrders };
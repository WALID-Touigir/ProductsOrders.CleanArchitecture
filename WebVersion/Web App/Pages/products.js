import {
  loadProductsPage,
  getProduct,
  addNewProduct,
  updateProduct,
  deleteProduct,
  updateStock,
  getSummary,
} from "../services/productService.js";

import { getUserRole } from "../services/authService.js";

import { store } from "../State/store.js";
import {
  showMessage,
  confirmModal,
  renderFooter,
  showLoading,
  hideLoading,
} from "../Utils/utilities.js";
import {
  mobileActionsModal,
  renderProductsTable,
  renderHeader,
  createAddUpdateProductModal,
  createUpdateProductStockModal,
} from "../UI/productUI.js";

const header = document.createElement("div");
const productsTable = document.createElement("div");
const footer = document.createElement("div");

function isAdmin() {
  let role = getUserRole();
  if (role) return role.toLowerCase() === "admin";
  return false;
}
async function initProductsPage(app = store.UI.app) {
  app.innerHTML = "";

  header.innerHTML = "";
  productsTable.innerHTML = "";
  footer.innerHTML = "";
  renderFooter(footer);
  app.appendChild(header);
  app.appendChild(productsTable);
  app.appendChild(footer);
  await initProducts();
}
async function initProducts() {
  let loader = document.createElement("div");
  showLoading(loader);
  app.appendChild(loader);

  try {
    let response = await getSummary();
    renderHeader(header, response.data, isAdmin());

    if (!response.success)
      showMessage(
        "There is no Information to display due to: " + response.error ??
          "No data",
        "error",
      );

    const page = store.pagination.products.currentPage;
    const pageSize = store.pagination.products.pageSize;

    response = null;
    response = await loadProductsPage(page, pageSize);

    renderProductsTable(
      productsTable,
      response.data,
      page,
      store.totalProducts,
      pageSize,
      isAdmin(),
    );

    if (!response.success)
      showMessage("There is no Products to display", "error");
  } finally {
    hideLoading(loader);
    loader.remove();
  }
}

async function setupGlobalEventListeners() {
  document.addEventListener("click", (e) => {
    if (
      e.target.classList.contains("header-btn") ||
      e.target.classList.contains("header-mobileBtn")
    ) {
      openAddUpdateModal();
    }
  });

  // Table Global Actions (Edit, Delete, Stock, Pagination)
  productsTable.addEventListener("click", async (e) => {
    const target = e.target;

    if (target.closest(".next-btn")) return nextPage(productsTable);
    if (target.closest(".prev-btn")) return prevPage(productsTable);

    const row = target.closest("tr");
    if (!row || !row.dataset.id) return;
    const productId = row.dataset.id;

    // Table Global Mobile Actions (Edit, Delete, Stock)

    if (e.target.classList.contains("mobileActions")) {
      let response = await getProduct(productId);
      if (!response.success) {
        showMessage("Opening Product Actions Failed!", "error");
        return;
      }
      openMobileActionsModal(response.data);
    }

    // Edit
    if (target.classList.contains("edit-btn")) {
      let response = await getProduct(productId);
      if (!response.success) {
        showMessage("Opening Product Failed!", "error");
        return;
      }
      openAddUpdateModal(response.data);
    }

    // Stock adjustment
    if (target.classList.contains("adjust-btn")) {
      const response = await getProduct(productId);
      if (!response.success) {
        showMessage("Opening Product Failed!", "error");
        return;
      }
      await openUpdateStockModal(productId, response.data.name);
    }

    // Delete
    if (target.classList.contains("delete-btn")) {
      const confirmed = await confirmModal(
        "Deleting Product",
        `Are you sure you want to delete product with ID = ${productId} ?`,
      );

      if (!confirmed) return;

      const result = await deleteProduct(productId);

      if (!result.success) {
        showMessage("Deleting Product Failed!", "error");
        return;
      }

      showMessage("Product Deleted Successfully!", "success");
      await initProducts();
    }
  });
}

setupGlobalEventListeners(); // for initialisation

function openMobileActionsModal(product) {
  const modal = mobileActionsModal(product.productID, product.name);
  document.body.appendChild(modal.overlay);

  // CLOSE
  modal.overlay.addEventListener("click", (e) => {
    if (e.target === modal.overlay) {
      closeModal(modal);
    }
  });

  // made action
  modal.actionsContainer.addEventListener("click", async (e) => {
    const productId = product.productID;

    // EDIT
    if (e.target.classList.contains("edit-btn")) {
      const response = await getProduct(productId);
      if (response.success) {
        openAddUpdateModal(response.data);
      }
      closeModal(modal);
    }

    // DELETE
    if (e.target.classList.contains("delete-btn")) {
      const confirmed = await confirmModal(
        "Delete Product",
        `Are you sure you want to delete ID ${productId}?`,
      );

      if (!confirmed) return;

      await deleteProduct(productId);
      await initProducts();
      closeModal(modal);
    }

    // STOCK
    if (e.target.classList.contains("adjust-btn")) {
      const response = await getProduct(productId);
      if (response.success) {
        await openUpdateStockModal(productId, response.data.name);
      }
      closeModal(modal);
    }
  });
}

async function nextPage(productsTable) {
  productsTable.innerHTML = "";

  let loader = document.createElement("div");
  showLoading(loader);
  productsTable.appendChild(loader);
  //await new Promise(requestAnimationFrame); //Forcing Browsers to render DOM updates immediately.

  try {
    const page = ++store.pagination.products.currentPage;
    const pageSize = store.pagination.products.pageSize;

    let result = await loadProductsPage(page, pageSize);

    if (!result.success) {
      showMessage("Failed to load products: " + result.error, "error");
      return;
    }

    //await new Promise((resolve) => setTimeout(resolve, 200));

    renderProductsTable(
      productsTable,
      result.data,
      page,
      store.totalProducts,
      pageSize,
      isAdmin(),
    );
  } finally {
    hideLoading(loader);
    loader.remove();
  }

  productsTable.scrollIntoView({ behavior: "smooth", block: "start" });
}
async function prevPage(productsTable) {
  productsTable.innerHTML = "";

  let loader = document.createElement("div");
  showLoading(loader);
  productsTable.appendChild(loader);
  //await new Promise(requestAnimationFrame);

  try {
    store.pagination.products.currentPage--;

    const page = store.pagination.products.currentPage;
    const pageSize = store.pagination.products.pageSize;

    const result = await loadProductsPage(page, pageSize);

    if (!result.success) {
      showError("Failed to load products: " + result.error);
      return;
    }

    renderProductsTable(
      productsTable,
      result.data,
      page,
      store.totalProducts,
      pageSize,
    );
  } finally {
    hideLoading(loader);
    loader.remove();
  }

  productsTable.scrollIntoView({ behavior: "smooth", block: "start" });
}

function openAddModal() {
  const modal = createAddProductModal();

  document.body.appendChild(modal.overlay);

  // CLOSE
  modal.cancelBtn.addEventListener("click", () => {
    closeModal(modal);
  });

  modal.overlay.addEventListener("click", (e) => {
    if (e.target === modal.overlay) {
      closeModal(modal);
    }
  });

  // SUBMIT
  modal.form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const product = {
      productID: 0,
      name: modal.inputs.nameInput.value,
      price: Number(modal.inputs.priceInput.value),
      stock: Number(modal.inputs.stockInput.value),
    };

    const loader = document.createElement("div");
    showLoading(loader);
    document.body.appendChild(loader);
    await new Promise(requestAnimationFrame);

    const result = await addNewProduct(product);

    hideLoading(loader);
    loader.remove();

    closeModal(modal);

    if (!result.success) {
      showMessage("Failed to add product: " + result.error, "error");
      return;
    }

    showMessage(
      `Product added successfully, with ID = ${result.data.productID}`,
      "success",
    );

    await initProducts();
  });
}

function openAddUpdateModal(oldProduct = undefined) {
  const modal =
    oldProduct === undefined
      ? createAddUpdateProductModal("Add New Product")
      : createAddUpdateProductModal("Update Product", oldProduct.productID);

  if (oldProduct !== undefined) {
    modal.inputs.nameInput.value = oldProduct.name;
    modal.inputs.priceInput.value = oldProduct.price;
    modal.inputs.stockInput.value = oldProduct.stock;
  }

  document.body.appendChild(modal.overlay);

  // CLOSE
  modal.cancelBtn.addEventListener("click", () => {
    closeModal(modal);
  });

  modal.overlay.addEventListener("click", (e) => {
    if (e.target === modal.overlay) {
      closeModal(modal);
    }
  });

  // SUBMIT
  modal.form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const product = {
      productID: oldProduct?.productID ?? 0,
      name: modal.inputs.nameInput.value,
      price: Number(modal.inputs.priceInput.value),
      stock: Number(modal.inputs.stockInput.value),
    };

    const loader = document.createElement("div");
    showLoading(loader);
    document.body.appendChild(loader);
    await new Promise(requestAnimationFrame);

    const result =
      oldProduct === undefined
        ? await addNewProduct(product)
        : await updateProduct(product);

    hideLoading(loader);
    loader.remove();

    closeModal(modal);

    if (!result.success && oldProduct === undefined) {
      showMessage("Failed to add product: " + result.error, "error");
      return;
    } else if (result.success && oldProduct === undefined) {
      showMessage(
        `Product added successfully, with ID = ${result.data.productID}`,
        "success",
      );
    }

    if (oldProduct !== undefined && result.success)
      showMessage(`Product Updated successfully !`, "success");
    else if (oldProduct !== undefined && !result.success) {
      showMessage("Failed to Update product: " + result.error, "error");
      return;
    }

    await initProducts();
  });
}
async function openUpdateStockModal(id, productName) {
  const modal = createUpdateProductStockModal();

  modal.productName.textContent = productName;
  document.body.appendChild(modal.overlay);

  // CLOSE
  modal.cancelBtn.addEventListener("click", () => {
    closeModal(modal);
  });

  modal.overlay.addEventListener("click", (e) => {
    if (e.target === modal.overlay) {
      closeModal(modal);
    }
  });

  // SUBMIT
  modal.form.addEventListener("submit", async (e) => {
    e.preventDefault();

    let stock = Number(modal.inputs.stockInput.value);

    const loader = document.createElement("div");
    showLoading(loader);
    document.body.appendChild(loader);
    await new Promise(requestAnimationFrame);

    const result = await updateStock(id, stock);

    hideLoading(loader);
    loader.remove();

    if (!result.success) {
      showMessage("Failed to update product Stock : " + result.error, "error");
      return;
    }
    closeModal(modal);

    showMessage(`Product Stock Updated successfully !`, "success");

    await initProducts();
  });
}

function closeModal(modal) {
  if (!modal.overlay || !document.body.contains(modal.overlay)) return;
  modal.overlay.remove();
}

export { initProductsPage };

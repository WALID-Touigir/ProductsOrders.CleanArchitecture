function renderProductsTable(
  container,
  products,
  page = 1,
  totalProductCount,
  pageSize = 10,
  isAdmin = false,
) {
  const oldTable = container.querySelector("table");
  const oldPagination = container.querySelector(".pagination");

  if (oldTable) oldTable.remove();
  if (oldPagination) oldPagination.remove();

  const table = document.createElement("table");
  table.classList.add("products-table");

  const tHeader = document.createElement("thead");
  tHeader.classList.add("products-table-header");

  const tBody = document.createElement("tbody");
  tBody.classList.add("products-table-body");

  const tr = document.createElement("tr");
  tr.classList.add("products-table-row");

  let headers = ["ID", "Name", "Price", "Stock"];
  if (isAdmin) headers.push("Actions");

  headers.forEach((title) => tr.appendChild(createCell(title, true)));
  tHeader.appendChild(tr);

  function createActionsCell() {
    let textContents = ["Edit", "Delete", "Inventory"];

    const cell = document.createElement("td");

    const editBtn = document.createElement("button");
    editBtn.textContent = textContents[0];
    editBtn.classList.add("action-btn", "edit-btn");

    const deleteBtn = document.createElement("button");
    deleteBtn.textContent = textContents[1];
    deleteBtn.classList.add("action-btn", "delete-btn");

    const adjustBtn = document.createElement("button");
    adjustBtn.textContent = textContents[2];
    adjustBtn.classList.add("action-btn", "adjust-btn");

    cell.appendChild(editBtn);
    cell.appendChild(deleteBtn);
    cell.appendChild(adjustBtn);
    return cell;
  }
  products.forEach((product) => {
    const tr = document.createElement("tr");

    const idCell = createCell(product.productID, false, true);

    tr.setAttribute("data-id", product.productID); // Store product ID for event handling
    tr.appendChild(idCell);
    tr.appendChild(createCell(product.name));
    tr.appendChild(createCell(`$${product.price.toFixed(2)}`));

    // creating colored Stock Dot and appending it to the stock cell
    const stockCell = document.createElement("td");
    const coloredDot = document.createElement("span"); // For colored dot
    coloredDot.textContent = product.stock;

    coloredDot.classList.add("stock");
    if (product.stock < 10) {
      coloredDot.classList.add("low-stock");
    } else if (product.stock < 20) {
      coloredDot.classList.add("medium-stock");
    } else {
      coloredDot.classList.add("high-stock");
    }
    stockCell.appendChild(coloredDot);
    tr.appendChild(stockCell);

    /******************** */

    if (isAdmin) tr.appendChild(createActionsCell()); // Placeholder for action buttons

    tr.classList.add("product-row");
    // tr.dataset.id = product.id; // Store product ID for event handling
    tBody.appendChild(tr);
  });

  table.appendChild(tHeader);
  table.appendChild(tBody);

  container.appendChild(table);
  container.appendChild(renderPagination(pageSize, page, totalProductCount));

  function renderPagination(pageSize, page = 1, totalProductCount) {
    const pagination = document.createElement("div");
    pagination.classList.add("pagination");

    const nextpageBtn = document.createElement("button");
    nextpageBtn.textContent = ">";
    nextpageBtn.classList.add("page-btn", "next-btn");

    const pageNumber = document.createElement("span");
    pageNumber.textContent = page;
    pageNumber.classList.add("page-number");

    const previouspageBtn = document.createElement("button");
    previouspageBtn.textContent = "<";
    previouspageBtn.classList.add("page-btn", "prev-btn");

    if (page <= 1) previouspageBtn.disabled = true;
    else previouspageBtn.disabled = false;
    if (page == Math.ceil(totalProductCount / pageSize))
      nextpageBtn.disabled = true;
    else nextpageBtn.disabled = false;

    pagination.appendChild(previouspageBtn);
    pagination.appendChild(pageNumber);
    pagination.appendChild(nextpageBtn);

    return pagination;
  }

  function createCell(text, isHeader = false, isIdCell = false) {
    const cell = isHeader
      ? document.createElement("th")
      : document.createElement("td");

    if (!isIdCell || !isAdmin) cell.textContent = text; // No action for none admin
    else {
      const mobileOptions = document.createElement("span");
      const ID = document.createElement("span");
      mobileOptions.textContent = "⋮";
      mobileOptions.classList.add("mobileActions");
      ID.textContent = text;
      cell.appendChild(mobileOptions);
      cell.appendChild(ID);
    }

    return cell;
  }
}

async function renderHeader(container, data, isAdmin = false) {
  container.innerHTML = "";

  function createCard(title, value, subtitle = "", valueColor = "#111") {
    const card = document.createElement("div");
    card.className = "stat-card";

    const t = document.createElement("div");
    t.className = "card-title";
    t.textContent = title;

    const v = document.createElement("div");
    v.className = "card-value";
    v.textContent = value;
    v.style.color = valueColor;

    card.appendChild(t);
    card.appendChild(v);

    if (subtitle) {
      const s = document.createElement("div");
      s.className = "card-subtitle";
      s.textContent = subtitle;
      s.style.color = valueColor;
      card.appendChild(s);
    }

    return card;
  }

  const wrapper = document.createElement("div");
  wrapper.className = "header-wrapper";

  // TOP SECTION
  const top = document.createElement("div");
  top.className = "header-top";

  const left = document.createElement("div");

  const title = document.createElement("h2");
  title.className = "header-title";
  title.textContent = "Product Catalog";

  const subtitle = document.createElement("p");
  subtitle.className = "header-subtitle";
  subtitle.textContent =
    "Manage your inventory and product listings efficiently.";

  left.appendChild(title);
  left.appendChild(subtitle);

  top.appendChild(left);

  if (isAdmin) {
    const button = document.createElement("button");
    button.className = "header-btn";
    button.textContent = "+ Add Product";
    top.appendChild(button);
  }

  // CARDS ROW
  const cardsRow = document.createElement("div");
  cardsRow.className = "cards-row";

  const totalProducts = createCard(
    "TOTAL PRODUCTS",
    data.totalProducts,
    "Inventory Overview",
    "#16a34a",
  );

  const lowStockCard = createCard(
    "LOW STOCK",
    data.lowStock,
    "Action Needed",
    "#dc2626",
  );

  const mediumStock = createCard(
    "MEDIUM STOCK",
    data.mediumStock,
    "Monitor Levels",
    "#FFA500",
  );

  const highStock = createCard("High Stock", data.highStock, "Stock Healthy");

  cardsRow.appendChild(totalProducts);
  cardsRow.appendChild(lowStockCard);
  cardsRow.appendChild(mediumStock);
  cardsRow.appendChild(highStock);

  wrapper.appendChild(top);
  wrapper.appendChild(cardsRow);

  if (isAdmin) {
    const mobileButton = document.createElement("button");
    mobileButton.className = "header-mobileBtn";
    mobileButton.textContent = "+ Add Product";
    wrapper.appendChild(mobileButton);
  }

  container.appendChild(wrapper);
}

function createAddUpdateProductModal(modalTitle, productID) {
  const overlay = document.createElement("div");
  overlay.classList.add("modal-overlay");

  const modal = document.createElement("div");
  modal.classList.add("modal");

  const title = document.createElement("h2");
  title.classList.add("modal-title");
  title.textContent = modalTitle ?? "Add New Product";

  const form = document.createElement("form");

  const idInput = document.createElement("input");
  if (productID !== undefined) {
    const productIDcell = document.createElement("div");
    const lblproductID = document.createElement("span");
    lblproductID.textContent = "Product ID ";

    idInput.value = productID ?? "0";
    idInput.placeholder = "Product ID";
    idInput.disabled = true;

    productIDcell.append(lblproductID, idInput);
    productIDcell.classList.add("Update-productID-cell");

    form.append(productIDcell);
  }

  const nameInput = document.createElement("input");
  nameInput.placeholder = "Product name";
  nameInput.required = true;

  const priceInput = document.createElement("input");
  priceInput.placeholder = "Price";
  priceInput.type = "number";
  priceInput.step = "0.01";
  priceInput.required = true;

  const stockInput = document.createElement("input");
  stockInput.placeholder = "Stock";
  stockInput.type = "number";
  stockInput.required = true;

  const submitBtn = document.createElement("button");
  submitBtn.textContent = "Save";
  submitBtn.type = "submit";

  const cancelBtn = document.createElement("button");
  cancelBtn.textContent = "Cancel";
  cancelBtn.type = "button";

  form.append(nameInput, priceInput, stockInput, submitBtn, cancelBtn);
  modal.append(title, form);
  overlay.appendChild(modal);

  return {
    overlay,
    form,
    cancelBtn,
    inputs: {
      nameInput,
      priceInput,
      stockInput,
    },
  };
}

function createUpdateProductStockModal() {
  const overlay = document.createElement("div");
  overlay.classList.add("modal-overlay");

  const modal = document.createElement("div");
  modal.classList.add("modal");

  const title = document.createElement("h2");
  title.textContent = "Update Product Stock";

  const productName = document.createElement("p");
  productName.classList.add("product-name");
  productName.textContent = "";

  const form = document.createElement("form");

  const stockInput = document.createElement("input");
  stockInput.placeholder = "Stock";
  stockInput.type = "number";
  stockInput.required = true;

  const submitBtn = document.createElement("button");
  submitBtn.textContent = "Save";
  submitBtn.type = "submit";

  const cancelBtn = document.createElement("button");
  cancelBtn.textContent = "Cancel";
  cancelBtn.type = "button";

  form.append(stockInput, submitBtn, cancelBtn);
  modal.append(title, productName, form);
  overlay.appendChild(modal);

  return {
    overlay,
    productName,
    form,
    cancelBtn,
    inputs: {
      stockInput,
    },
  };
}


function createMobileActionsCell() {
  let textContents = ["Edit", "Delete", "Update Stock"];
  
  const container = document.createElement("div");
  
  const editBtn = document.createElement("button");
  editBtn.textContent = textContents[0];
  editBtn.classList.add("action-btn", "edit-btn");

  const deleteBtn = document.createElement("button");
  deleteBtn.textContent = textContents[1];
  deleteBtn.classList.add("action-btn", "delete-btn");

  const adjustBtn = document.createElement("button");
  adjustBtn.textContent = textContents[2];
  adjustBtn.classList.add("action-btn", "adjust-btn");

  container.appendChild(editBtn);
  container.appendChild(deleteBtn);
  container.appendChild(adjustBtn);
  return container;
}

function mobileActionsModal(id, name) {
  const overlay = document.createElement("div");
  overlay.classList.add("modal-overlay");
  
  const modal = document.createElement("div");
  modal.classList.add("modal");
  
  const title = document.createElement("h2");
  title.textContent = "Product Actions";
  
  const productInfo = document.createElement("div");
  productInfo.classList.add("mobile-action-productInfo")

  const productID = document.createElement("span");
  productID.textContent = `Product ID: ${id}`;

  const productName = document.createElement("span");
  productName.textContent = "Product Name: " + name;
  
  productInfo.appendChild(productID);
  productInfo.appendChild(productName);

  const actionsContainer = createMobileActionsCell();
  actionsContainer.classList.add("mobile-Actions")

  modal.appendChild(title);
  modal.appendChild(productInfo);
  modal.appendChild(actionsContainer);

  overlay.appendChild(modal);

  return {
    overlay,
    modal,
    actionsContainer,
  };
}

export {
  mobileActionsModal,
  renderHeader,
  renderProductsTable,
  createAddUpdateProductModal,
  createUpdateProductStockModal,
};

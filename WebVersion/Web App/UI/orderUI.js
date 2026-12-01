export function renderOrdersTable(tableContainer, orders, isAdmin) {
    
  tableContainer.innerHTML = "";
  const table = document.createElement("table");
  table.classList.add("products-table","orders-table");

  const tHeader = document.createElement("thead");
  tHeader.classList.add("products-table-header");

  const tBody = document.createElement("tbody");
  tBody.classList.add("products-table-body");

  const tr = document.createElement("tr");
  tr.classList.add("products-table-row");

  let headers = ["ID", "Product Name", "Quantity", "Date"];
  if (isAdmin) headers.push("Actions");

  headers.forEach((title) => tr.appendChild(createCell(title, true)));
  tHeader.appendChild(tr);

  orders.forEach((order) => {
    const tr = document.createElement("tr");

    const idCell = createCell(order.id, false, true);

    tr.setAttribute("data-id", order.id); // Store order ID for event handling
    tr.appendChild(idCell);
    tr.appendChild(createCell(order.productInfo.name));
    tr.appendChild(createCell(order.quantity));
    tr.appendChild(createCell(order.orderDate.split("T")[0] ??""));

    /******************** */

    if (isAdmin) tr.appendChild(createActionsCell()); // Placeholder for action buttons

    tr.classList.add("product-row");

    tBody.appendChild(tr);
  });

  table.appendChild(tHeader);
  table.appendChild(tBody);

  tableContainer.appendChild(table);
  
  function createCell(text, isHeader = false, isIdCell = false) {
    const cell = isHeader
      ? document.createElement("th")
      : document.createElement("td");

    if (!isIdCell || !isAdmin)  cell.textContent = text;
    else {
      const mobileOptions = document.createElement("span");
      const ID = document.createElement("span");
      mobileOptions.textContent = "⋮";
      mobileOptions.classList.add("mobileActions","orders-mobileActions");
      ID.textContent = text;
      cell.appendChild(mobileOptions);
      cell.appendChild(ID);
    }

    return cell;
  }
}


function createActionsCell() {
  let textContents = ["Edit", "Delete"];

  const cell = document.createElement("td");

  const editBtn = document.createElement("button");
  editBtn.textContent = textContents[0];
  editBtn.classList.add("action-btn", "edit-btn","edit-order-btn");

  const deleteBtn = document.createElement("button");
  deleteBtn.textContent = textContents[1];
  deleteBtn.classList.add("action-btn", "delete-btn","delete-order-btn");

  cell.appendChild(editBtn);
  cell.appendChild(deleteBtn);
  return cell;
}
export async function renderHeader(container, data, isAdmin = false) {
  container.innerHTML = "";

  function createCard(title, value, svg, valueColor = "#111") {

    const card = document.createElement("div");
    card.className = "stat-card";

    const t = document.createElement("div");
    t.className = "card-title";
    t.textContent = title;

    const iconValue = document.createElement("div");
    iconValue.classList.add("iconValue");

    const icon = document.createElement("div");
    icon.classList.add("orders-icon");
    icon.innerHTML = svg;

    const v = document.createElement("span");
    v.className = "card-value";
    v.textContent = value;
    v.style.color = valueColor;

    iconValue.appendChild(icon);
    iconValue.appendChild(v);

    card.appendChild(t);
    card.appendChild(iconValue);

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
  title.textContent = "Orders Catalog";

  const subtitle = document.createElement("p");
  subtitle.className = "header-subtitle";
  subtitle.textContent =
    "Manage your inventory and orders listings efficiently.";

  left.appendChild(title);
  left.appendChild(subtitle);

  top.appendChild(left);

  const button = document.createElement("button");
  button.className = "orders-header-btn";
  button.textContent = "+ Add Order";
  top.appendChild(button);

  // CARDS ROW
  const cardsRow = document.createElement("div");
  cardsRow.className = "cards-row";

  if (isAdmin) {
    let svg = `<svg
    xmlns="http://www.w3.org/2000/svg"
    width="128"
    height="128"
    viewBox="0 0 24 24"
    fill="none"
>
    <rect
        x="5"
        y="3"
        width="14"
        height="18"
        rx="2"
        stroke="#2563EB"
        stroke-width="2"
    />
    
    <path
        d="M9 8H15"
        stroke="#2563EB"
        stroke-width="2"
        stroke-linecap="round"
    />
    
    <path
        d="M9 12H15"
        stroke="#2563EB"
        stroke-width="2"
        stroke-linecap="round"
    />
    
    <path
        d="M9 16H15"
        stroke="#2563EB"
        stroke-width="2"
        stroke-linecap="round"
    />
    
    <circle
        cx="7"
        cy="8"
        r="0.8"
        fill="#2563EB"
    />
    
    <circle
        cx="7"
        cy="12"
        r="0.8"
        fill="#2563EB"
    />
    
    <circle
        cx="7"
        cy="16"
        r="0.8"
        fill="#2563EB"
    />
</svg>`;
    let totalOrders = createCard(
      "TOTAL Orders",
      data.totalOrders,
      svg,
      "#2563EB",
    );
    cardsRow.appendChild(totalOrders);
  }

  let svg = `<svg
    xmlns="http://www.w3.org/2000/svg"
    width="128"
    height="128"
    viewBox="0 0 24 24"
    fill="none"
>
    <!-- Order document -->
    <rect
        x="4"
        y="3"
        width="12"
        height="18"
        rx="2"
        stroke="#16A34A"
        stroke-width="2"
    />

    <path
        d="M7 8H13"
        stroke="#16A34A"
        stroke-width="2"
        stroke-linecap="round"
    />

    <path
        d="M7 12H13"
        stroke="#16A34A"
        stroke-width="2"
        stroke-linecap="round"
    />

    <path
        d="M7 16H11"
        stroke="#16A34A"
        stroke-width="2"
        stroke-linecap="round"
    />

    <!-- User badge -->
    <circle
        cx="18"
        cy="9"
        r="3"
        stroke="#16A34A"
        stroke-width="2"
    />

    <path
        d="M14.5 20C15.2 17.8 16.8 16.5 18 16.5C19.2 16.5 20.8 17.8 21.5 20"
        stroke="#16A34A"
        stroke-width="2"
        stroke-linecap="round"
    />
</svg>`;
  let AllmyOrders = createCard(
    "My Orders",
    data.myOrders,
    svg,
    "#16a34a",
  );
  cardsRow.appendChild(AllmyOrders);

  wrapper.appendChild(top);
  wrapper.appendChild(cardsRow);

  const mobileButton = document.createElement("button");
  mobileButton.classList.add("orders-header-mobileBtn");
  mobileButton.textContent = "+ Add Order";
  wrapper.appendChild(mobileButton);

  container.appendChild(wrapper);
}

export function addUpdateOrderModal(orderInfo) {

  const overlay = document.createElement("div");
  overlay.classList.add("modal-overlay");

  const modal = document.createElement("div");
  modal.classList.add("modal");

  const isUpdate = orderInfo !== undefined && orderInfo !== null;

  const title = document.createElement("h2");
  title.classList.add("modal-title");
  title.textContent = isUpdate ? "Update Order" : "Add New Order";

  const form = document.createElement("form");

  // ===================== ORDER ID (UPDATE ONLY) =====================
  const orderIdInput = document.createElement("input");

  if (isUpdate) {
    const orderIdCell = document.createElement("div");

    const lblOrderID = document.createElement("span");
    lblOrderID.textContent = "Order ID ";

    orderIdInput.value = orderInfo.id ?? "";
    orderIdInput.disabled = true;
    orderIdInput.required = true;

    orderIdCell.append(lblOrderID, orderIdInput);
    orderIdCell.classList.add("Update-orderID-cell");

    form.append(orderIdCell);
  }

  // ===================== PRODUCT ID =====================
  const productIdInput = document.createElement("input");
  productIdInput.placeholder = "Product ID";
  productIdInput.type = "number";
  productIdInput.required = true;

  if (isUpdate) productIdInput.value = orderInfo.productID ?? "";

  const productIdCell = document.createElement("div");
  const lblProductID = document.createElement("span");
  lblProductID.textContent = "Product ID ";

  productIdCell.append(lblProductID, productIdInput);
  productIdCell.classList.add("order-productID-cell");

  // ===================== QUANTITY =====================
  const quantityInput = document.createElement("input");
  quantityInput.placeholder = "Quantity";
  quantityInput.type = "number";
  quantityInput.required = true;

  if (isUpdate) quantityInput.value = orderInfo.quantity ?? "";

  const quantityCell = document.createElement("div");
  const lblQuantity = document.createElement("span");
  lblQuantity.textContent = "Quantity ";

  quantityCell.append(lblQuantity, quantityInput);
  quantityCell.classList.add("order-quantity-cell");

  // ===================== DATE (AUTO TODAY) =====================
  const dateInput = document.createElement("input");
  dateInput.type = "text";
  dateInput.disabled = true;

  const today = new Date().toISOString().split("T")[0];
  dateInput.value = today;

  const dateCell = document.createElement("div");
  const lblDate = document.createElement("span");
  lblDate.textContent = "Order Date ";

  dateCell.append(lblDate, dateInput);
  dateCell.classList.add("order-date-cell");

  // ===================== BUTTONS =====================
  const submitBtn = document.createElement("button");
  submitBtn.textContent = isUpdate ? "Update" : "Save";
  submitBtn.type = "submit";

  const cancelBtn = document.createElement("button");
  cancelBtn.textContent = "Cancel";
  cancelBtn.type = "button";

  // ===================== APPEND =====================
  form.append(
    productIdCell,
    quantityCell,
    dateCell,
    submitBtn,
    cancelBtn
  );

  modal.append(title, form);
  overlay.appendChild(modal);

  return {
    overlay,
    form,
    cancelBtn,
    submitBtn,
    inputs: {
      orderIdInput,
      productIdInput,
      quantityInput,
      dateInput,
    },
    isUpdate,
  };
}  

export function openOrderMobileActionsModal(id, name, quantity)
{
  const overlay = document.createElement("div");
  overlay.classList.add("modal-overlay");
  
  const modal = document.createElement("div");
  modal.classList.add("modal");
  
  const title = document.createElement("h2");
  title.textContent = "Order Actions";
  
  const orderInfo = document.createElement("div");
  orderInfo.classList.add("mobile-action-productInfo");

  const orderID = document.createElement("span");
  orderID.innerHTML = `Order ID: <b style="color:#2563eb">${id}</b>`;

  const productName = document.createElement("span");
  productName.innerHTML = `Product Name: <b style="color:#16a34a">${name}</b>`;

  const orderQuantity = document.createElement("span");
  orderQuantity.innerHTML = `Product quantity: <b style="color:#f59e0b">${quantity}</b>`;
  
  orderInfo.appendChild(orderID);
  orderInfo.appendChild(productName);
  orderInfo.appendChild(orderQuantity);

  const actionsContainer = createActionsCell();
  actionsContainer.classList.add("mobile-Actions");

  modal.appendChild(title);
  modal.appendChild(orderInfo);
  modal.appendChild(actionsContainer);

  overlay.appendChild(modal);

  return {
    overlay,
    modal,
    actionsContainer,
  };
}
import { store } from "../State/store.js";
import { renderHeader, renderTable } from "../UI/usersUI.js";
import { getUsers as getAllUsers, getUsersSummary } from "../services/usersService.js";
import { renderFooter, showMessage } from "../utils/utilities.js";

const header = document.createElement("div");
const productsTable = document.createElement("div");
const footer = document.createElement("div");

async function initUsersPage(app = store.UI.app) {
  app.innerHTML = "";

  header.innerHTML = "";
  productsTable.innerHTML = "";
  footer.innerHTML = "";
  app.appendChild(header);
  app.appendChild(productsTable);
  app.appendChild(footer);
  
  await renderUsersHeader();
  await renderUsersTable();
  renderFooter(footer);
}

async function renderUsersTable() {
  

  let response = await getAllUsers();
  if(!response.success)
  {
    showMessage("Loading Users Table Failed !","error")
    return;
  }
  renderTable(header, response.data);

}

async function renderUsersHeader() {
  
  let response = await getUsersSummary();
  if(!response.success)
  {
    showMessage("Loading Users Summary Failed !","error")
    return;
  }

  renderHeader(header, response.data);
}

export { initUsersPage };

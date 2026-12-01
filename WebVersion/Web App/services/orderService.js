import {
  getOrders,
  myOrders,
  getOrderByID,
  editOrder,
  removeOrder,
  addOrder,
  ordersSummary,
} from "../api/orders.js";

async function getAllOrders() {
  return await getOrders();
}
async function getOrdersSummary() {
  
  return await ordersSummary();
}
async function getMyOrders() {
  //orders associated to the JWT logged user
  return await myOrders();
}

async function getOrder(ID) {
  return await getOrderByID(ID);
}

async function addNewOrder(order) {
  return await addOrder(order);
}
async function updateOrder(order) {
  return await editOrder(order);
}
async function deleteOrder(ID) {
  return await removeOrder(ID);
}

export {
  getOrdersSummary,
  getAllOrders,
  getMyOrders,
  getOrder,
  updateOrder,
  deleteOrder,
  addNewOrder,
};

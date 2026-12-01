import { isValidProduct } from "../utils/validator.js";
import { store } from "../State/store.js";
import {
  getProductsPage,
  getProductByID,
  addProduct,
  updateProduct as updatePro,
  deleteProduct as deletePro,
  updateStock as updateSto,
  getProductsSummary
} from "../api/products.js";

async function loadProductsPage(pageNumber,pageSize) {

  const response = await getProductsPage(pageNumber,pageSize);

  if (!response.success) {
    store.totalProducts = 0;
    store.products = [];
  return { success: false, data: [], error:  "Products not loaded" };
  }

  store.totalProducts = response.data.totalCount;
  store.products = response.data.products;

  return {success: true,data: store.products,error: "",};
}

async function getProduct(id) {
  let response = await getProductByID(id);

  if (response.success) {
    return { success: true, data: response.data, error: "" };
  }
  return { success: false, data: null, error: response.error };
}

async function addNewProduct(data) {
  if (!isValidProduct(data)) return { success: false, error: "Invalid Data" };

  let response = await addProduct(data);

  if (response.success) {
    return { success: true, data : response.data , error: "" };
  }
  return { success: false, data : null, error: response.error };
}

async function updateProduct(data) {
  if (!isValidProduct(data)) return { success: false, error: "Invalid Data" };

  let response = await updatePro(data);

  if (response.success) {
    return { success: true, error: "" };
  }
  return { success: false, error: response.error };
}

async function deleteProduct(id) {
  if (!id || id <= 0) return { success: false, error: "Invalid ID" };

  let response = await deletePro(id);

  if (response.success) {
    return { success: true, error: "" };
  }
  return { success: false, error: response.error };
}

async function updateStock(id, quantity) {
  if (id < 0 || quantity < 0) return { success: false, error: "Invalid Data" };

  let response = await updateSto(id, quantity);

  if (response.success) {
    return { success: true, error: "" };
  }
  return { success: false, error: response.error };
}
async function getSummary() {
  let response = await getProductsSummary();

  if (response) {
    return {
      success: true,
      data: response.data,
      error: "",
    };
  }
  return { success: false, data: null, error: "No data Is available " };
}
export {
  getSummary,
  loadProductsPage,
  getProduct,
  addNewProduct,
  updateProduct,
  deleteProduct,
  updateStock
};

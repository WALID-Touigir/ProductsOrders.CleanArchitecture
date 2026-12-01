import { request } from "./client.js";

async function getProductsPage(pageNumber, pageSize)
{
    return await request("/Products/ProductsPage",{method: "GET",
    query: {
      pageNumber,
      pageSize
    }});

}

async function getProductByID(ID)
{
    return await request(`/Products/${ID}`,{method: "GET"});

}
async function getProductsSummary()
{
    return await request(`/Products/Summary`,{method: "GET"});

}

async function addProduct(product)
{
    return await request(`/Products`,{method: "POST",body:product});

}
async function updateProduct(product)
{
    return await request(`/Products/${product.productID}`,{method: "PUT",body:product});

}
async function deleteProduct(ID)
{
    return await request(`/Products/${ID}`,{method: "DELETE"});

}
async function updateStock(productID,newStock)
{
    return await request(`/Products/${productID}/Stock`,{method: "PUT", body:newStock});

}


export { getProductsPage, getProductByID, addProduct, updateProduct, deleteProduct, updateStock, getProductsSummary };
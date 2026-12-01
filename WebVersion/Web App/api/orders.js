
import { request } from "./client.js";

async function getOrders()
{
    return await request("/Orders/All");

}
async function ordersSummary()
{
    return await request("/Orders/Summary");

}
async function myOrders() //orders associated to the JWT logged user
{
    return await request("/Orders/MyOrders");
}

async function getOrderByID(ID)
{
    return await request(`/Orders/${ID}`);

}

async function addOrder(order)
{
    return await request(`/Orders`,{method: "POST",body:order});

}
async function editOrder(order)
{
    return await request(`/Orders/${order.ID}`,{method: "PUT",body:order});

}
async function removeOrder(ID)
{
    return await request(`/Orders/${ID}`,{method: "DELETE"});

}

export {getOrders,myOrders,getOrderByID,editOrder,removeOrder,addOrder, ordersSummary}
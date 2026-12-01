import { request } from "./client.js";


async function getAllUsers()
{
    return await request("/Users/All");

}
export {getAllUsers}
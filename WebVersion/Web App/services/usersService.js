

import {getAllUsers} from "../api/users.js"

async function getUsers()
{
    return await getAllUsers();
}
async function getUsersSummary() //Later I should add this endpoint 
{
    let response = await getAllUsers();

    if (response.success) {
        const totalUsers = response.data.length;

        const adminUsers = response.data.filter(
            user => user.role.toLowerCase() === "admin"
        ).length;

        const customerUsers = response.data.filter(
            user => user.role.toLowerCase() === "customer"
        ).length;

        response.data = {
            totalUsers,
            adminUsers,
            customerUsers
        };
    }

    return response;
}

export { getUsers, getUsersSummary}
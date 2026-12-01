const store = {
  products: [],
  totalProducts: 0,
  orders: [],
  users: [],
  pagination: {
    products: {
      currentPage: 1,
      pageSize: 10,
    },
    orders: {
      currentPage: 1,
      pageSize: 10,
    },
  },

  UI: {app}
};
export { store };

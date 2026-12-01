function isValidProduct(data) {
  return (
    data &&
    typeof data.name === "string" &&
    data.name.trim() !== "" &&
    typeof data.price === "number" &&
    !Number.isNaN(data.price) &&
    data.price > 0 &&
    Number.isInteger(data.stock) &&
    data.stock >= 0
  );
}

export { isValidProduct };

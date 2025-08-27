import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7160/api", // tu backend .NET
  headers: {
    "Content-Type": "application/json",
  },
});

export default api;
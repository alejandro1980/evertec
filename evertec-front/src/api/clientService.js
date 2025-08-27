import api from "./axios";

export const getClients = () => api.get("/clients");
export const getClientById = (id) => api.get(`/clients/${id}`);
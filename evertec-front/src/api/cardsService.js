import api from "./axios";

// Obtener todas las tarjetas
export const getCards = () => api.get("/cards");

// Obtener tarjeta por id
export const getCardById = (id) => api.get(`/cards/${id}`);

// Crear tarjeta
export const createCard = (card) => api.post("/cards", card);

// Modificar estado detarjeta
export const updateCardState = (id, card) => api.put(`/cards/${id}/state`, card);

// Modificar tarjeta
export const updateCard = (id, card) => api.put(`/cards/${id}`, card);

// Eliminar tarjeta
export const deleteCard = (id) => api.delete(`/cards/${id}`);

export const getCardByClientId = (id) => api.get(`/cards/by-client/${id}`);
import { useEffect, useState } from "react";
import { getCards } from "../api/cardsService";

export default function CardsList() {
  const [cards, setCards] = useState([]);

  useEffect(() => {
    getCards()
      .then(res => setCards(res.data))
      .catch(err => console.error("Error:", err));
  }, []);

  return (
    <div>
      <h2>Listado de Tarjetas</h2>
      <ul>
        {cards.map(card => (
          <li key={card.idTarjeta}>
            {card.numeroEnmascarado} - {card.nombreCliente} ({card.estadoNombre})
          </li>
        ))}
      </ul>
    </div>
  );
}
      
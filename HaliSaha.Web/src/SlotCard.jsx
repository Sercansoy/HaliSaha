export default function SlotCard({ slot, onReserve }) {
  const statusText = {
    Available: "Müsait",
    Booked: "Dolu",
    Past: "Geçmiş",
  };
  return (
    <div className={slot.status === "Available" ? "card" : "card passive"}>
      <p className="slot-time"> {slot.startTime.slice(0, 5)}</p>
      <p> {slot.price} TL</p>
      <p className="slot-status"> {statusText[slot.status]}</p>
      {slot.status === "Available" && (
        <button
          type="button"
          className="reserve-button"
          onClick={() => onReserve(slot)}
        >
          Rezerve et
        </button>
      )}
    </div>
  );
}

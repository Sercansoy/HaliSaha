const reservationStatusText = {
  Pending: "Beklemede",
  Confirmed: "Onaylandı",
  Cancelled: "İptal edildi",
};

export default function ReservationCard({ reservation, onCancel }) {
  const parts = reservation.startTime.split("T");
  const date = parts[0];
  const time = parts[1].slice(0, 5);

  const dateParts = date.split("-");
  const formattedDate = `${dateParts[2]}.${dateParts[1]}.${dateParts[0]}`;
  const isPast = new Date(reservation.startTime) < new Date();

  return (
    <div
      className={
        reservation.status === "Cancelled" || isPast ? "card passive" : "card"
      }
    >
      <p className="slot-time">
        {formattedDate} {time}
      </p>
      <p>{reservation.price ? `${reservation.price} TL` : "Fiyat yok"}</p>
      <p className="slot-status">{reservationStatusText[reservation.status]}</p>

      {reservation.status === "Pending" && !isPast && (
        <button
          type="button"
          className="cancel-button"
          onClick={() => onCancel(reservation.id)}
        >
          İptal et
        </button>
      )}
    </div>
  );
}

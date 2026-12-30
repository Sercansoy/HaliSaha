export default function FacilityCard({ name, district, isSelected, onClick }) {
  return (
    <div
      className={isSelected ? "card clickable selected" : "card clickable"}
      onClick={onClick}
    >
      <p>
        {name} - {district}
      </p>
    </div>
  );
}

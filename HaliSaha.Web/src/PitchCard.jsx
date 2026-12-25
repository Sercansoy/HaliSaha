export default function PitchCard({ name, isIndoor, isSelected, onClick }) {
  return (
    <div
      className={isSelected ? "card clickable selected" : "card clickable"}
      onClick={onClick}
    >
      <p>Saha: {name}</p>
      <p>Durum: {isIndoor ? "Kapalı Saha" : "Açık Saha"}</p>
    </div>
  );
}

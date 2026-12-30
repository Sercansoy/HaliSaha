import formatDate from "./formatDate";

export default function DateButtons({ selectedDate, onSelect }) {
  const today = formatDate(new Date());

  const tomorrowDate = new Date();
  tomorrowDate.setDate(tomorrowDate.getDate() + 1);
  const tomorrow = formatDate(tomorrowDate);

  const dayAfterDate = new Date();
  dayAfterDate.setDate(dayAfterDate.getDate() + 2);
  const dayAfter = formatDate(dayAfterDate);

  const dates = [today, tomorrow, dayAfter];

  const dateLabels = ["Bugün", "Yarın", "Öbür gün"];

  return (
    <div>
      {dates.map((d, index) => (
        <button
          key={d}
          onClick={() => {
            onSelect(d);
          }}
          className={d === selectedDate ? "date-button active" : "date-button"}
        >
          {dateLabels[index]}
        </button>
      ))}
    </div>
  );
}

import { useState } from "react";
import "./App.css";
import PitchCard from "./PitchCard";

function App() {
  const [count, setCount] = useState(0);

  return (
      <section id="center">
        <div>
          <h1>HalıSaha'ya Hoş Geldin</h1>
        </div>
        <button
          type="button"
          className="counter"
          onClick={() => setCount((count) => count + 1)}
        >
          Count is {count}
        </button>
        <button type="button" className="delete" onClick={() => setCount(0)}>
          sil
        </button>
        <PitchCard name="Merkez Saha" price={1500} />
        <PitchCard name="Bayrampaşa Saha" price={1500} />
      </section>
      
  );
}

export default App;

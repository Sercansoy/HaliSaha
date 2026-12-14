import { useState, useEffect } from "react";
import "./App.css";
import PitchCard from "./PitchCard";

function App() {
  const [count, setCount] = useState(0);
  const [facilities, setFacilities] = useState([]);
  const pitches = [
    {id:1, name: "Merkez Saha", price: 1500},
    {id:2, name: "Bayrampaşa Saha", price: 1200},
  ];
useEffect(() => {
          fetch("https://localhost:7018/api/facilities")
          .then((res) => res.json())
          .then((data) => setFacilities(data))
        }, []);
  return (
      <section id="center">
        <div>
          <h1>HalıSaha'ya Hoş Geldin</h1>
        </div>
        <div>
          <h2>Tesisler</h2>
        </div>

        {facilities.map((x) => (
          <div key={x.id} className="card">
            <p>{x.name} - {x.district}</p>
          </div>
        ))}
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
        {pitches.map((p) =>( <PitchCard key={p.id} name={p.name} price={p.price} />))}
        
      </section>
      
  );
}

export default App;

import { useState, useEffect } from "react";
import "./App.css";
import PitchCard from "./PitchCard";

function App() {
  const [facilities, setFacilities] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const pitches = [
    {id:1, name: "Merkez Saha", price: 1500},
    {id:2, name: "Bayrampaşa Saha", price: 1200},
  ];
useEffect(() => {
          fetch("https://localhost:7018/api/facilities")
          .then((res) => {
            if(!res.ok){
              throw new Error("Tesisler yüklenmedi");
            }
            return res.json();
          })
          .then((data) => setFacilities(data))
          .catch((err) => {
            setError(err.message);
          })
          .finally(()=>{
            setLoading(false);
          })
        }, []);
        if(loading) return <p>Yükleniyor...</p>
        if(error) return <p>{error}</p>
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
        {pitches.map((p) =>( <PitchCard key={p.id} name={p.name} price={p.price} />))}
        
      </section>
      
  );
}

export default App;

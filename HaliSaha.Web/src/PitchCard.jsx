export default function PitchCard({name, price}){
    return(
        <div className="card">
            <p>Saha: {name}</p>
            <p>Saatlik fiyat: {price} TL</p>
        </div>
    )
}
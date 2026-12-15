export default function PitchCard({name, isIndoor, onClick}){
    return(
        <div className="card" onClick={onClick}>
            <p>Saha: {name}</p>
            <p>Durum: {isIndoor ? "Kapalı Saha" : "Açık Saha"}</p>
        </div>
    )
}
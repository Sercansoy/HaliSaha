export default function PitchCard({name, isIndoor}){
    return(
        <div className="card">
            <p>Saha: {name}</p>
            <p>Durum: {isIndoor ? "Kapalı Saha" : "Açık Saha"}</p>
        </div>
    )
}
import { useState } from 'react'
import 'bootstrap/dist/css/bootstrap.css'


export default function App() {

  const [adres, setAdres] = useState("");
  const [login, setLogin] = useState("");
  const [haslo, setHaslo] = useState("");
  const [czyAutoHaslo, setCzyAutoHaslo] = useState(true);
  const [zapisz, setZapisz] = useState(false);
  const [zapisAdres, setZapisAdres] = useState("");
  const [zapisLogin, setZapisLogin] = useState("");
  const [zapisHaslo, setZapisHaslo] = useState("");
  const [czyZapisAutoHaslo, setCzyZapisAutoHaslo] = useState(true);


  return <div className='App m-5 container'>
    <div className='row'>
      <h1>Menadżer haseł - wykonał 00000000000</h1>
    </div>
    <div className='row'>
      <label>
        Adres WWW:<br />
        <input type='text' className='form-control' placeholder='Adres strony WWW' value={adres} onChange={e => setAdres(e.target.value)} />
      </label>
    </div>
    <div className='row'>
      <label>
        Login:<br />
        <input type='text' className='form-control' placeholder='Twój login' value={login} onChange={e => setLogin(e.target.value)} />
      </label>
    </div>
    <div className='row'>
      <label >
        <input type='checkbox' className='me-1' checked={czyAutoHaslo} onChange={e => setCzyAutoHaslo(e.target.checked)} />
        Wygeneruj hasło
      </label>
    </div>
    <div className='row'>
      <label >
        Hasło:<br />
        <input type='password' className='form-control' disabled={czyAutoHaslo} value={haslo} onChange={e => setHaslo(e.target.value)} />
      </label>
    </div>
    <input type='button' className='btn btn-primary mt-3 mb-3' value="Zapisz" onClick={() => {
      setZapisAdres(adres);
      setZapisLogin(login);
      setZapisHaslo(czyAutoHaslo ? "Hasło wygenerowane automatycznie" : haslo);
      setCzyZapisAutoHaslo(czyAutoHaslo);
      setZapisz(true);
    }} />

    {zapisz ? <>
      <div className='row'>
        <p className='text-primary'>Adres: {zapisAdres}</p>
      </div>
      <div className='row'>
        <p>Login: {zapisLogin}</p>
      </div>
      <div className='row'>
        <p>{czyZapisAutoHaslo ? "" : "Hasło: "}{zapisHaslo}</p>
      </div>
    </> : ""}
  </div>
}

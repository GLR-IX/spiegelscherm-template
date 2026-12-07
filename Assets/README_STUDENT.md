# Spiegelscherm Basis

1. Open dit project in Unity 6 (6000.0.32f1). Wacht tot alles geladen is.
2. De scene `Assets/Scenes/Start` wordt vanzelf gemaakt bij de eerste keer openen.
3. Druk op Play. Beweeg de muis: de camera schuift mee (nep-hoofd).
4. Toets 1 t/m 9 simuleert een NFC-tag (FAKE1 t/m FAKE9).
5. Open `Assets/Data/NfcTagMap` en voeg regels toe: tag-id, naam en prefab.
6. Sleep je eigen prefab in een regel en toets het nummer. Je object verschijnt.
7. Echte NFC? Zet bij `NfcReader` de juiste COM-poort (bijvoorbeeld COM3).
8. Echte hoofdtracking? Zet `Fake Mode` uit bij `HeadTracker` (UDP-poort 9000).
9. Het scherm is staand: 1080 x 1920. Zet Game view op die maat.
10. Hulp nodig? Vraag je docent.

Toets 1-9 doet meteen iets: `NfcTagMap` heeft al 9 vormen (FAKE1-FAKE9). Echte tag? Scan hem, kopieer het id uit de Console en zet het in een nieuwe regel met je prefab.

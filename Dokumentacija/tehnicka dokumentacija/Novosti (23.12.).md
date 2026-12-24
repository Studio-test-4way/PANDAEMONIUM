- napravljen zvuk za level "Misao"
- napravljen UI za health i stamina bar i dodani u igricu
- dodana nova walk animacija skeletona
- dodan pause menu

<div style="background:#171923; padding:20px; border-radius:14px; color:white;">
  <p style="color:#a5b4fc; letter-spacing:3px;">
    ♫ LEVEL "Misao" ZVUK
  </p>

  <audio controls style="width:100%;">
    <source src="p/Dokumentacija/Resursi/Zvuk/level_misao.wav" type="audio/mpeg">
  </audio>

</div>

<div style="
  display:grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap:15px;
  margin:15px 0;
">

  <!-- VIDEO 1 -->
  <div style="
    background:#171923;
    color:white;
    padding:15px;
    border-radius:15px;
  ">
    <video controls style="
      width:100%;
      border-radius:10px;
      display:block;
      background:#000;
    ">
      <source src="p/Dokumentacija/Resursi/Video/igrica1.mp4" type="video/mp4">
    </video>

    <h3 style="margin-bottom:0;">Showcase</h3>
  </div>

  <!-- VIDEO 2 -->
  <div style="
    background:#171923;
    color:white;
    padding:15px;
    border-radius:15px;
  ">
    <video controls style="
      width:100%;
      border-radius:10px;
      display:block;
      background:#000;
    ">
      <source src="p/Dokumentacija/Resursi/Video/walking_skeleton1.mp4" type="video/mp4">
    </video>

    <h3 style="margin-bottom:0;">Walking Skeleton Novi</h3>
  </div>

</div>

<div style="
  display:grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap:20px;
  margin:20px 0;
">

  <div style="
    background:#171923;
    color:white;
    padding:20px;
    border-radius:15px;
  ">
    <img src="p/Dokumentacija/Resursi/Slike/Healthbar_full 1.png"
         alt="Idle Skeleton"
         style="
           width:100%;
           height:200px;
           object-fit:contain;
           border-radius:10px;
           display:block;
           background:#000;
         ">

    <h3 style="margin-bottom:0;">Health bar</h3>
  </div>

  <div style="
    background:#171923;
    color:white;
    padding:20px;
    border-radius:15px;
  ">
    <img src="p/Dokumentacija/Resursi/Slike/Stamina_bar_full 1.png"
         alt="Walking Skeleton Novi"
         style="
           width:100%;
           height:200px;
           object-fit:contain;
           border-radius:10px;
           display:block;
           background:#000;
         ">

    <h3 style="margin-bottom:0;">Stamina bar</h3>
  </div>

</div>

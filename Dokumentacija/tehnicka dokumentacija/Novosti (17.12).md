- napravljen je prvi zvuk u igrici (kratka pjesma za main menu)
- model skeletona je dodan u igricu sa svojim hitboxom
- health bar system
- damage system
- enemy health system 
- idle skeleton animation
- walking skeleton animation

<div style="background:#171923; padding:20px; border-radius:14px; color:white;">
  <p style="color:#a5b4fc; letter-spacing:3px;">
    ♫ MAIN MENU ZVUK
  </p>

  <audio controls style="width:100%;">
    <source src="p/Dokumentacija/Resursi/Zvuk/main menu.wav" type="audio/mpeg">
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
      <source src="p/Dokumentacija/Resursi/Video/idle_skeleton.mp4" type="video/mp4">
    </video>

    <h3 style="margin-bottom:0;">Idle Skeleton</h3>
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
      <source src="p/Dokumentacija/Resursi/Video/walking_skeleton.mp4" type="video/mp4">
    </video>

    <h3 style="margin-bottom:0;">Walking Skeleton</h3>
  </div>

</div>

![[Skeleton_igra.png|338]]
# three.js: open a door

1. Download the [Passenger Car](https://polymolly.dev/model/passenger-car) as **GLB** and save it next to
   `index.html` as `passenger-car.glb`.
2. Serve the folder (for example `npx serve .`) and open it: the button opens and closes the doors, the bonnet and
   the boot.

Each moving part is its own node with its origin on the hinge. `GLTFLoader` puts the glTF extras on
`object.userData`, so `userData.polymolly.part` tells the node's kind, axis (radians for a hinge, meters for a slide)
and its open end.

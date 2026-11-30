# Micrófono y Cámara - Interfaces Inteligentes

## Sonido

Para el sonido utilicé la clase ```AudioSource``` y sobre todo sus métodos ```Play()``` y ```Stop()```.  

Para ver el vídeo haz click [aquí](./media/Sonido.mp4) y para ver el script hazlo [aquí](./scripts/sonido.cs).  

## Micrófono

Para la grabación del sonido usé la clase ```Microphone```, principalmente con su métodos ```Start()``` y ```End()```. Para la reproducción del sonido grabado usé ```AudioSource```.  

Para ver el vídeo haz click [aquí](./media/Microfono.mp4) (**Posiblemente sea necesario subir el volumen**) y para ver el script hazlo [aquí](./scripts/microfono.cs).  

## Cámara

Para la captura de la cámara usé la clase ```WebCamTexture``` con su métodos ```Play()```, ```Stop()``` y ```Pause()```; también usé la propiedad ```isPlaying```. Para la reproducción del sonido grabado usé ```AudioSource```. Para guardar una captura utilicé una IA para que escribiera esa parte del código, el método que se encarga de guardar la imagen es ```WriteAllBytes()``` de la clase ```File```.

Para ver el vídeo haz click [aquí](./media/Camara.mp4) y para ver el script hazlo [aquí](./scripts/camara.cs). 

## Autor

- Andrés David Riera Rivera
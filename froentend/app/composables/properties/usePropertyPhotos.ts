import type { Property } from '~/types/api'
import type { PropertyImageRepository } from '~/types/ports'

export function usePropertyPhotos(
  orgId: string,
  editing: Ref<Property | null>,
  action: AsyncAction,
  repository: PropertyImageRepository = usePropertyImageRepository(orgId),
) {
  const setImages = (images: string[]) => { editing.value = { ...editing.value!, images } }

  function upload(files: File[]) {
    return action.run(async () => {
      for (const file of files) setImages(await repository.upload(editing.value!.id, file))
    })
  }

  function remove(path: string) {
    return action.run(async () => setImages(await repository.remove(editing.value!.id, path)))
  }

  return { upload, remove }
}

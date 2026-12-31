import type { Invitation } from '~/types/api'

export function useInvitationLinks(action: AsyncAction) {
  const { origin } = useRequestURL()

  const linkFor = (i: Invitation) => `${origin}/invite/${i.id}`
  const mailFor = (i: Invitation) => `mailto:${i.email}?subject=${encodeURIComponent('Join our team on Realnest')}`
    + `&body=${encodeURIComponent(`Open this link and sign in with ${i.email} to join:\n${linkFor(i)}`)}`
  const isExpired = (i: Invitation) => new Date(i.expiresAt).getTime() <= Date.now()

  async function copy(i: Invitation) {
    action.reset()
    try {
      await navigator.clipboard.writeText(linkFor(i))
      action.notice.value = 'Link copied.'
    }
    catch {
      action.message.value = `Copy this link: ${linkFor(i)}`
    }
  }

  return { mailFor, isExpired, copy }
}

begin;
insert into storage.buckets (id, name, public, file_size_limit, allowed_mime_types)
values ('property-images', 'property-images', true, 5000000, array['image/jpeg','image/png','image/webp'])
on conflict (id) do nothing;

create policy "property images add" on storage.objects for insert to authenticated
with check (bucket_id = 'property-images'
  and private.is_paid(((storage.foldername(name))[1])::uuid)
  and (private.me(((storage.foldername(name))[1])::uuid)).role in ('owner','admin','employee'));

create policy "property images read" on storage.objects for select to authenticated
using (bucket_id = 'property-images'
  and (private.me(((storage.foldername(name))[1])::uuid)).id is not null);

create policy "property images remove" on storage.objects for delete to authenticated
using (bucket_id = 'property-images'
  and (private.me(((storage.foldername(name))[1])::uuid)).role in ('owner','admin','employee'));
commit;

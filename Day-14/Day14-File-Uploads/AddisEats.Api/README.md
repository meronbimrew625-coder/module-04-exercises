# Day 14 — File Uploads and Storage

.NET 8 capstone exercise scaffold. Open `AddisEats.Api.csproj` in Visual Studio.

## Run
```powershell
dotnet restore
dotnet run --urls http://localhost:5080
```
Swagger: `http://localhost:5080/swagger`.

The sample project uses the JWT configuration pattern from the earlier capstone. Set a development signing key with user-secrets and use a token containing `role=Restaurant` and `restaurant_id=restaurant-1` for menu item 1; a courier token needs `role=Courier`. Do not use the development fallback key outside local practice.

## Exercises — make one commit per exercise

1. **Storage abstraction.** `IFileStorage` and `LocalFileStorage` are implemented and registered scoped. The default path is `../AddisEats.Uploads`, outside the project folder. Confirm it is ignored by `.gitignore`.
2. **Restaurant menu photo upload.** `POST /api/v1/menu-items/{id}/photo` checks the restaurant claim against the menu item's owner, applies a 5 MB request limit, and documents response types. Verify all response cases in Swagger.
3. **Validation.** The service checks maximum size, extension allow-list, and declared content type. Catalogue codes are `UPLOAD_FILE_TOO_LARGE`, `UPLOAD_EXTENSION_NOT_ALLOWED`, `UPLOAD_CONTENT_TYPE_MISMATCH`, and `UPLOAD_INVALID_SIGNATURE`.
4. **Signature check (important).** The implementation checks JPEG SOI bytes (`FF D8 FF`) and the PNG signature. Rename a plain text file to `.jpg`, upload it with `Content-Type: image/jpeg`, and record the `UPLOAD_INVALID_SIGNATURE` response. Then upload a real JPEG and confirm success. Extension and content type alone are not proof of file format.
5. **Stream rewind experiment.** Temporarily remove `input.Position = 0;` in `MenuPhotoService.SaveMenuPhotoAsync`. Upload a valid image and inspect the saved file: it will be empty or contain no image bytes because the signature read consumed the stream. Restore the rewind and repeat; the stored image should open normally.
6. **Safe names and Location.** Storage uses a GUID filename; original filename is retained separately in the in-memory metadata. Successful upload returns 201 Created with a Location URL to the read endpoint. Verify the `Location` response header.
7. **Read endpoints and cache policy.** Public menu photo GET returns `Cache-Control: public, max-age=3600`. Courier confirmation POST/GET requires Courier role and its GET response is `Cache-Control: private, no-store`.
8. **Replacement cleanup.** Upload three different photos to the same menu item. After each upload, inspect `../AddisEats.Uploads`; only the latest menu photo should remain (plus any courier confirmation files you created). Record filenames and results below.

## Evidence to record

- Exercise 4: renamed text `.jpg` response body and real JPEG success response.
- Exercise 5: describe the broken file before restoring stream rewind.
- Exercise 6: capture 201 status, `Location`, generated storage filename, and original filename metadata.
- Exercise 7: capture both Cache-Control headers.
- Exercise 8: record the three upload results and remaining disk filenames.

## Important implementation notes
- Metadata is held in memory for this training scaffold. Restarting the app clears metadata; use a database in a real capstone.
- Local storage is outside the project and ignored by Git. Never serve uploaded files directly from a project `wwwroot` folder without deliberate security controls.
- For production, add malware scanning, image decoding/re-encoding, quotas, authorization tests, durable metadata, and robust cleanup/retry handling.
- The scaffold validates file signatures for JPEG and PNG, but it does not fully decode image files. A valid header alone does not prove the entire file is a healthy image.
